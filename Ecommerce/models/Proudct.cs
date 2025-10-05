using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Ecommerce.models
{
    public class Proudct
    {
        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string Name { get; set; }

        public int Stock {  get; set; }
        public decimal Price { get; set; }

        public List<Order>? Orders { get; set; }

        public int? categoryId {  get; set; }

        [ForeignKey("categoryId")]
        public Category? Category { get; set; }

    }
}
