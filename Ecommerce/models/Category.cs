using System.ComponentModel.DataAnnotations;

namespace Ecommerce.models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<Proudct>? Proudcts
        {
            get; set;
        }
    }
}
