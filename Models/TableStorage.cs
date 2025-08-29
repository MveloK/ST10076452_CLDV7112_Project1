using Azure;
using Azure.Data.Tables;
using System;
using System.Threading.Tasks;

namespace CLDV7112_Proj1_ST10076452.Models
{
    public class TableStorage
    {
        private readonly TableClient _customerTable;
        private readonly TableClient _productTable;

        public TableStorage(string connectionString)
        {
            _customerTable = new TableClient(connectionString, "Customers");
            _customerTable.CreateIfNotExists();

            _productTable = new TableClient(connectionString, "Products");
            _productTable.CreateIfNotExists();
        }


        public async Task UpsertCustomerAsync(CustomerEntity customer)
        {
            if (string.IsNullOrEmpty(customer.RowKey))
                customer.RowKey = Guid.NewGuid().ToString();

            await _customerTable.UpsertEntityAsync(customer);
        }

        public async Task DeleteCustomerAsync(string rowKey)
        {
            await _customerTable.DeleteEntityAsync("Customer", rowKey);
        }


        public async Task UpsertProductAsync(ProductEntity product)
        {
            if (string.IsNullOrEmpty(product.RowKey))
                product.RowKey = Guid.NewGuid().ToString();

            await _productTable.UpsertEntityAsync(product);
        }

        public async Task DeleteProductAsync(string rowKey)
        {
            await _productTable.DeleteEntityAsync("Product", rowKey);
        }
    }
}
