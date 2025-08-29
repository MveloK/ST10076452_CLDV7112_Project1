using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLDV7112_Proj1_ST10076452.Models
{
    public class ProductsModel
    {

        [Key]
        public int ProductID { get; set; }

        [StringLength(50)]
        public string? ProductName { get; set; }

        [StringLength(50)]
        public string? ProductType { get; set; }

        public int? Stock { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public double Price { get; set; }

        
        [StringLength(225)]
        public string? ImageURL { get; set; }

    }
}
