using Ecommerce.Dto;
using Ecommerce.Interface;
using Ecommerce.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomer _db;

        public CustomerController(ICustomer db) { 
        
            _db = db;
        }
        [HttpPost]
        public  async Task <IActionResult> addCustomer(CreateCustomerDto customer)
        {
          await _db.addCustomer(customer);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
          await _db.DeleteCustomer(id);
            return Ok();
        }
        [HttpGet]
        public async Task<ActionResult<List<Customer>>> GetAll()
        {
            var r = await _db.GetAll();

            var res = r.Select(c=>new GetCustomerDto
            {
                Name = c.Name,
 EmailAddress = c.EmailAddress,
 PhoneNumber = c.PhoneNumber,
            } ).ToList();   
            return Ok(r);
        }
         [HttpGet("{id}")]
        public async Task<ActionResult< Customer>> GetById(int id)
        {
           var r =await _db.GetById(id);
            var res = new GetCustomerDto
            {
                Name = r.Name,
                EmailAddress = r.EmailAddress,
                PhoneNumber = r.PhoneNumber,

            };
            return Ok(res);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> updateCustomer(CreateCustomerDto customer, int id)
        {
           await  _db.updateCustomer(customer, id);
            return Ok();
        }
    }
}
