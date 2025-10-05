using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.models
{
    public class CustomerProfile
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Address { get; set; }
        public int Age { get; set; }
        public int? CustomerID { get; set; }
        [ForeignKey("CustomerID]")]
        public Customer? Customer { get; set; }
    }
}
