using Azure.Storage.Queues;
using System;
using System.Threading.Tasks;

namespace CLDV7112_Proj1_ST10076452.Services
{
    public class QueueService
    {
        private readonly string _connectionString;
        private readonly string _queueName;

        public QueueService(string connectionString, string queueName)
        {
            _connectionString = connectionString;
            _queueName = queueName;
        }

        public async Task SendMessageAsync(string message)
        {
            var queueClient = new QueueClient(_connectionString, _queueName);
            await queueClient.CreateIfNotExistsAsync();
            await queueClient.SendMessageAsync(message);
        }
    }
}
