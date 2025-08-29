namespace CLDV7112_Proj1_ST10076452.Services
{
    using Azure;
    using Azure.Storage.Files.Shares;
    using Azure.Storage.Files.Shares.Models;
    using System.IO;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    public class AzureFileService
    {
        private readonly string _connectionString;
        private readonly string _shareName;

        public AzureFileService(string connectionString, string shareName)
        {
            _connectionString = connectionString;
            _shareName = shareName;
        }

        private ShareDirectoryClient GetRootDirectory()
        {
            var share = new ShareClient(_connectionString, _shareName);
            share.CreateIfNotExists();
            return share.GetRootDirectoryClient();
        }

        // Upload file (contracts/logs)
        public async Task UploadFileAsync(Stream fileStream, string fileName)
        {
            var directory = GetRootDirectory();
            var file = directory.GetFileClient(fileName);

            await file.CreateAsync(fileStream.Length);
            await file.UploadRangeAsync(
                new HttpRange(0, fileStream.Length),
                fileStream
            );
        }

        // Download file
        public async Task<Stream> DownloadFileAsync(string fileName)
        {
            var directory = GetRootDirectory();
            var file = directory.GetFileClient(fileName);

            if (await file.ExistsAsync())
            {
                var response = await file.DownloadAsync();
                return response.Value.Content;
            }

            return null;
        }

        // List all files
        public async Task<List<string>> ListFilesAsync()
        {
            var directory = GetRootDirectory();
            var files = new List<string>();

            await foreach (ShareFileItem item in directory.GetFilesAndDirectoriesAsync())
            {
                if (!item.IsDirectory)
                {
                    files.Add(item.Name);
                }
            }

            return files;
        }

        // Delete file
        public async Task DeleteFileAsync(string fileName)
        {
            var directory = GetRootDirectory();
            var file = directory.GetFileClient(fileName);
            await file.DeleteIfExistsAsync();
        }
    }
}
