using Azure;
using Azure.Data.Tables;
using System;

namespace CLDV7112_Proj1_ST10076452.Models
{
    public class CustomerEntity : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string? Name { get; set; } 
        public string? Surname { get; set; } 
        public string? Email { get; set; } 
        public int? PhoneNumber { get; set; } 

        public CustomerEntity() { }

        public CustomerEntity(string partitionKey, string rowKey, string name,string surname, string email, int phoneNumber)
        {
            PartitionKey = partitionKey;
            RowKey = rowKey;
            Name = name;
            Surname = surname;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}
