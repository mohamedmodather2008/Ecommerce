using Ecommerce.Dto;
using Ecommerce.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrderController(AppDbContext db) 
        {
        _db = db;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var r = _db.orders.Select(x => new GetOrderDto
            {

                TotalAmount = x.TotalAmount,
            }).ToList();
            if (r == null)
            {
                return NotFound("No Orders Now");

            }
            return Ok(r);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var r = _db.orders.Where(x => x.Id == id).Select(c => new GetOrderDto
            {
                TotalAmount = c.TotalAmount,
            }).FirstOrDefault();
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);
        }
        [HttpPost]
        public IActionResult AddOrder(Order order) 
        {
            if (order == null) 
            {
                return BadRequest();
            }
            if (!ModelState.IsValid) 
            {
                return BadRequest();
            
            }
            _db.orders.Add(order);
            _db.SaveChanges();
            return Ok(order);
        
        }
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(Order order, int id) 
        {
            var r = _db.orders.Find(id);
            if(r == null)
            {
                return NotFound() ;
            }
            r.Date = order.Date;
            r.TotalAmount = order.TotalAmount;
            _db.orders.Update(order);
            _db.SaveChanges();
            return Ok(order);
        
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id) 
        {
        var r = _db.orders.Find(id);
            if( r == null)
            {
                return NotFound();
            }
            _db.orders.Remove(r);
            _db.SaveChanges();
            return Ok(r);
        
        }
    }
}
