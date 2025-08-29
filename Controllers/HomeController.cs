using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Files.Shares;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using CLDV7112_Proj1_ST10076452.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace CLDV7112_Proj1_ST10076452.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TableServiceClient _tableServiceClient;
        private readonly QueueClient _queueClient;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly ShareClient _shareClient;
        private readonly string _blobContainerName;

        public HomeController(
            ILogger<HomeController> logger,
            TableServiceClient tableServiceClient,
            QueueClient queueClient,
            BlobServiceClient blobServiceClient,
            ShareClient shareClient,
            IConfiguration configuration)
        {
            _logger = logger;
            _tableServiceClient = tableServiceClient;
            _queueClient = queueClient;
            _blobServiceClient = blobServiceClient;
            _shareClient = shareClient;
            _blobContainerName = configuration["AzureStorage:BlobContainerName"] ?? string.Empty;
        }

        #region Customers

        public IActionResult Customer()
        {
            var customerTable = _tableServiceClient.GetTableClient("Customers");
            var customers = customerTable.Query<CustomerEntity>().ToList();
            return View(customers);
        }

        public IActionResult CreateCustomer() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCustomer(CustomerEntity model)
        {
            if (!ModelState.IsValid) return View(model);

            model.PartitionKey = "Customer";
            model.RowKey ??= Guid.NewGuid().ToString();

            try
            {
                var customerTable = _tableServiceClient.GetTableClient("Customers");
                await customerTable.CreateIfNotExistsAsync();
                await customerTable.UpsertEntityAsync(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer.");
            }

            return RedirectToAction(nameof(Customer));
        }

        public async Task<IActionResult> EditCustomer(string partitionKey, string rowKey)
        {
            var customerTable = _tableServiceClient.GetTableClient("Customers");
            var customer = await customerTable.GetEntityAsync<CustomerEntity>(partitionKey, rowKey);
            return View(customer.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCustomer(CustomerEntity model)
        {
            if (!ModelState.IsValid) return View(model);

            model.RowKey ??= Guid.NewGuid().ToString();

            try
            {
                var customerTable = _tableServiceClient.GetTableClient("Customers");
                await customerTable.UpsertEntityAsync(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing customer.");
            }

            return RedirectToAction(nameof(Customer));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCustomer(string partitionKey, string rowKey)
        {
            try
            {
                var customerTable = _tableServiceClient.GetTableClient("Customers");
                await customerTable.DeleteEntityAsync(partitionKey, rowKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer.");
            }

            return RedirectToAction(nameof(Customer));
        }

        #endregion

        #region Products

        public IActionResult Products()
        {
            var productTable = _tableServiceClient.GetTableClient("Products");
            var products = productTable.Query<ProductEntity>().ToList();
            return View(products);
        }

        public IActionResult AddProducts() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProducts(ProductEntity model, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid) return View(model);

            model.PartitionKey = "Product";
            model.RowKey ??= Guid.NewGuid().ToString();

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_blobContainerName);
                await containerClient.CreateIfNotExistsAsync();
                var blobClient = containerClient.GetBlobClient(ImageFile.FileName);

                using var stream = ImageFile.OpenReadStream();
                await blobClient.UploadAsync(stream, overwrite: true);
                model.ImageURL = blobClient.Uri.ToString();
            }

            try
            {
                var productTable = _tableServiceClient.GetTableClient("Products");
                await productTable.CreateIfNotExistsAsync();
                await productTable.UpsertEntityAsync(model);
                await _queueClient.CreateIfNotExistsAsync();
                await _queueClient.SendMessageAsync($"New product added: {model.ProductName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product.");
            }

            return RedirectToAction(nameof(Products));
        }

        public async Task<IActionResult> EditProducts(string partitionKey, string rowKey)
        {
            var productTable = _tableServiceClient.GetTableClient("Products");
            var product = await productTable.GetEntityAsync<ProductEntity>(partitionKey, rowKey);
            return View(product.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProducts(ProductEntity model, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid) return View(model);

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_blobContainerName);
                await containerClient.CreateIfNotExistsAsync();
                var blobClient = containerClient.GetBlobClient(ImageFile.FileName);

                using var stream = ImageFile.OpenReadStream();
                await blobClient.UploadAsync(stream, overwrite: true);
                model.ImageURL = blobClient.Uri.ToString();
            }

            try
            {
                var productTable = _tableServiceClient.GetTableClient("Products");
                await productTable.UpsertEntityAsync(model);
                await _queueClient.CreateIfNotExistsAsync();
                await _queueClient.SendMessageAsync($"Product updated: {model.ProductName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing product.");
            }

            return RedirectToAction(nameof(Products));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(string partitionKey, string rowKey)
        {
            var productTable = _tableServiceClient.GetTableClient("Products");
            var product = await productTable.GetEntityAsync<ProductEntity>(partitionKey, rowKey);

            if (!string.IsNullOrEmpty(product.Value.ImageURL))
            {
                try
                {
                    var containerClient = _blobServiceClient.GetBlobContainerClient(_blobContainerName);
                    var blobName = product.Value.ImageURL.Split('/').Last();
                    var blobClient = containerClient.GetBlobClient(blobName);
                    await blobClient.DeleteIfExistsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting image.");
                }
            }

            try
            {
                await productTable.DeleteEntityAsync(partitionKey, rowKey);
                await _queueClient.CreateIfNotExistsAsync();
                await _queueClient.SendMessageAsync($"Product deleted: {product.Value.ProductName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product.");
            }

            return RedirectToAction(nameof(Products));
        }

        #endregion

        #region Contracts & Logs (Azure Files)

        public async Task<IActionResult> Contracts()
        {
            await _shareClient.CreateIfNotExistsAsync();
            var directoryClient = _shareClient.GetRootDirectoryClient();
            var fileNames = new List<string>();

            await foreach (var fileItem in directoryClient.GetFilesAndDirectoriesAsync())
            {
                if (fileItem.IsDirectory == false)
                {
                    fileNames.Add(fileItem.Name);
                }
            }
            return View(fileNames);
        }

        [HttpPost]
        public async Task<IActionResult> UploadContract(IFormFile contractFile)
        {
            if (contractFile == null || contractFile.Length == 0)
                return BadRequest("No file selected.");

            await _shareClient.CreateIfNotExistsAsync();
            var directoryClient = _shareClient.GetRootDirectoryClient();
            var fileClient = directoryClient.GetFileClient(contractFile.FileName);

            using var stream = contractFile.OpenReadStream();
            await fileClient.CreateAsync(contractFile.Length);
            await fileClient.UploadAsync(stream);

            return RedirectToAction("Contracts");
        }

        public async Task<IActionResult> DownloadContract(string fileName)
        {
            await _shareClient.CreateIfNotExistsAsync();
            var directoryClient = _shareClient.GetRootDirectoryClient();
            var fileClient = directoryClient.GetFileClient(fileName);

            if (await fileClient.ExistsAsync())
            {
                var fileDownloadInfo = await fileClient.DownloadAsync();
                return File(fileDownloadInfo.Value.Content, fileDownloadInfo.Value.ContentType, fileName);
            }
            return NotFound();
        }

        #endregion

        #region Admin

        public async Task<IActionResult> Admin()
        {
            await _queueClient.CreateIfNotExistsAsync();
            var response = await _queueClient.PeekMessagesAsync(maxMessages: 32);
            PeekedMessage[] messages = response.Value;
            return View(messages);
        }

        #endregion

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}