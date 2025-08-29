using Microsoft.EntityFrameworkCore;
using CLDV7112_Proj1_ST10076452.Models;

namespace CLDV7112_Proj1_ST10076452.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<ProductsModel> Products { get; set; }
    }
}
