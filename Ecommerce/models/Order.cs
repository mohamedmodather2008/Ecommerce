using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public Decimal TotalAmount { get; set; }


        public int? CustomerId  { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        public List< Proudct>? Proudct { get; set; }

       
    }
}
