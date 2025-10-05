using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Dto
{
    public class GetCustomerDto
    {
        public string Name { get; set; }
        public string EmailAddress { get; set; }
        public int PhoneNumber { get; set; }
    }
    public class CreateCustomerDto
    {
        public string Name { get; set; }
        public string EmailAddress { get; set; }
        public int PhoneNumber { get; set; }

        public string passeword { get; set; }

        public string confirmpass { get; set; }
    }
}
