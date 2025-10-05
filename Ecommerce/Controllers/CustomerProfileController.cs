using Ecommerce.Dto;
using Ecommerce.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerProfileController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CustomerProfileController(AppDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var r = _db.customerProfiles.Select(x=> new GetCustomerProfileDto
            {
                Address = x.Address,
                Age = x.Age,
            }). ToList();
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);

        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var r = _db.customerProfiles.Where(x=>x.Id==id).Select(c=>new GetCustomerProfileDto
            {
                 Age = c.Age,
                 Address = c.Address,
            }).FirstOrDefault();
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);

        }
        [HttpPost]
        public IActionResult AddCustomerProfile(CustomerProfile customerProfile)
        {
            if (customerProfile == null)
            {

                return BadRequest();
            }
            if(!ModelState.IsValid)
            
            {
                return BadRequest();                
            
            }
            _db.customerProfiles.Add(customerProfile);
            _db.SaveChanges();
            return Ok(customerProfile);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateCustomerProfilex(CustomerProfile customerProfile,int id)
        {
            var r= _db.customerProfiles.Find(id);
            if(r == null)
            {
                return NotFound();
            }
            r.Address = customerProfile.Address;
            r.Age = customerProfile.Age;
            _db.customerProfiles.Update(r);
            _db.SaveChanges();
            return Ok(customerProfile);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCustomerProfilex(int id) 
        {
        var r=_db.customerProfiles.Find(id);
            if( r == null)
            {
                return NotFound();
            }    
            _db.customerProfiles.Remove(r);
            _db.SaveChanges();
            return Ok(r);
        
        }
    }
}
