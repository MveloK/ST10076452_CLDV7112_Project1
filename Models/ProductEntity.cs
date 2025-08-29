using Azure;
using Azure.Data.Tables;

namespace CLDV7112_Proj1_ST10076452.Models
{
    public class ProductEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Product";
        public string RowKey { get; set; }

        public string? ProductName { get; set; }
        public string? ProductType { get; set; }
        public int? Stock { get; set; }
        public double Price { get; set; }
        public string? ImageURL { get; set; }

        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }

        public ProductEntity() { }

        public ProductEntity(string productName, int stock, double price, string imageUrl)
        {
            RowKey = Guid.NewGuid().ToString();
            ProductName = productName;
            Stock = stock;
            Price = price;
            ImageURL = imageUrl;
        }
    }
}
