using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace CLDV7112_Proj1_ST10076452.Models
{
    public class CustomerModel
    {
        [Key]
        public int ID { get; set; }

        [StringLength(50)]
        public string? Name { get; set; }

        [StringLength(50)]
        public string? Surname { get; set; }

        [StringLength(50)]
        public string? Email { get; set; }

        public int? PhoneNumber { get; set; }


    }
}
