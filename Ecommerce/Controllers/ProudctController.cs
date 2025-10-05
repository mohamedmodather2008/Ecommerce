using Ecommerce.Dto;
using Ecommerce.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProudctController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProudctController(AppDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult GetAllProudct()
        {
            var r = _db.Proudcts.Select(x=>new GetProudctDto
            {
                Name = x.Name,  
                Price=x.Price,
            }). ToList();
            if (r == null)
            {
                return NotFound();
            }

            return Ok(r);
        }
        [HttpGet("{id}")]
        public IActionResult GetProudctById(int id)
        {
            var r = _db.Proudcts.Where(x=>x.Id==id).Select(c=>new GetProudctDto
            {
             Price=c.Price,
             Name=c.Name,
            }).FirstOrDefault();
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);
        }
    
      [HttpGet("{name:alpha}")]
        public IActionResult GetProudctById(string name)
        {
            var r = _db.Proudcts.FirstOrDefault(x=>x.Name==name);
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);
        }
        [HttpPost]
        public IActionResult AddProudct(Proudct proudct)
        {
            if (proudct == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _db.Proudcts.Add(proudct);
            _db.SaveChanges();
            return Ok(proudct);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProudct(Proudct proudct, int id) 
        {
            var r = _db.Proudcts.Find(id);
            if(r == null)
            {
                return NotFound();
            }
            r.Name = proudct.Name;
            r.Price = proudct.Price;
            _db.Proudcts.Update(r);
            _db.SaveChanges();
            return Ok(r);
        
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProudct(int id) 
        {
            var r = _db.Proudcts.Find(id);
            if (r== null)
            {
                return NotFound();

               
            }
               _db.Proudcts.Remove(r);
                _db.SaveChanges();
            return  Ok(r);
        
        }

        [HttpGet("Q1")]
        public IActionResult Q1()
        {
            var result = _db.orders.Where(o => o.TotalAmount > 1000).ToList();
            return Ok(result);
        }

        [HttpGet("Q2")]
        public IActionResult Q2()
        {
            var result = _db.Proudcts.Where(p => p.Stock == 0).ToList();
            return Ok(result);
        }

        [HttpGet("Q3")]
        public IActionResult Q3()
        {
            var result = _db.orders.Where(o => o.Date == DateTime.Now).ToList();
            return Ok(result);
        }



        [HttpGet("Q4")]
        public IActionResult Q4()
        {
            var result = _db.Customers.Select(c => c.EmailAddress).ToList();
            return Ok(result);
        }

        [HttpGet("Q5")]
        public IActionResult Q5()
        {
            var result = _db.Customers.SelectMany(c => c.Orders).SelectMany(o => o.Proudct).ToList();
            return Ok(result);
        }

        [HttpGet("Q6")]
        public IActionResult Q6()
        {
            var result = _db.orders.SelectMany(o => o.Proudct).Select(p => p.Name).ToList();
            return Ok(result);
        }

        [HttpGet("Q7")]
        public IActionResult Q7()
        {
            var result = _db.orders.Where(o => o.Proudct.Count > 2)
                .Select(o => new { o.Id, Products = o.Proudct.Select(p => p.Name).ToList() })
                .ToList();
            return Ok(result);
        }

        [HttpGet("Q8")]
        public IActionResult Q8()
        {
            var result = _db.orders.Select(o => new
            {
                o.Id,
                Products = o.Proudct.Where(p => p.Price > 100).ToList()
            }).ToList();
            return Ok(result);
        }

        [HttpGet("Q9")]
        public IActionResult Q9()
        {
            var result = _db.orders.Where(o => o.Proudct.Count > 2)
                .Select(o => new
                {
                    o.Id,
                    Products = o.Proudct.Where(p => p.Price > 100).ToList()
                }).ToList();
            return Ok(result);
        }


        // -------------------- FIRST / SINGLE --------------------

        [HttpGet("Q10")]
        public IActionResult Q10(int customerId)
        {
            var result = _db.orders.FirstOrDefault(o => o.CustomerId == customerId);
            return Ok(result);
        }


        // -------------------- ORDERBY / THENBY --------------------

        [HttpGet("Q11")]
        public IActionResult Q11()
        {
            var result = _db.orders.OrderBy(o => o.Date)
                .Select(o => new { o.Id, o.Date, Products = o.Proudct.Select(p => p.Name).ToList() })
                .ToList();
            return Ok(result);
        }

        [HttpGet("Q12")]
        public IActionResult Q12()
        {
            var result = _db.orders.Select(o => new
            {
                o.Id,
                Products = o.Proudct.OrderBy(p => p.Price).ToList()
            }).ToList();
            return Ok(result);
        }

        [HttpGet("Q13")]
        public IActionResult Q13()
        {
            var result = _db.orders.Where(o => o.Proudct.Count > 2)
                .OrderBy(o => o.Date).ToList();
            return Ok(result);
        }

        [HttpGet("Q14")]
        public IActionResult Q14()
        {
            var result = _db.Proudcts.Where(p => p.Price > 100)
                .OrderBy(p => p.Name).Select(p => p.Name).ToList();
            return Ok(result);
        }

        [HttpGet("Q15")]
        public IActionResult Q15()
        {
            var result = _db.orders.Where(o => o.Proudct.Count > 2)
                .OrderByDescending(o => o.TotalAmount)
                .Select(o => new { o.Id, o.TotalAmount, Count = o.Proudct.Count })
                .ToList();
            return Ok(result);
        }


        // -------------------- GROUPBY & JOIN --------------------

        [HttpGet("Q16")]
        public IActionResult Q16()
        {
            var result = _db.orders.GroupBy(o => o.CustomerId)
                .Select(g => new { CustomerId = g.Key, Total = g.Sum(x => x.TotalAmount), Count = g.Count() })
                .ToList();
            return Ok(result);
        }

        [HttpGet("Q17")]
        public IActionResult Q17()
        {
            var result = _db.orders.Join(_db.Customers, o => o.CustomerId, c => c.Id,
                (o, c) => new { c.Name, o.Id, o.TotalAmount }).ToList();
            return Ok(result);
        }

        [HttpGet("Q18")]
        public IActionResult Q18()
        {
            var result = _db.Proudcts.Join(_db.Categories, p => p.categoryId, cat => cat.Id,
                (p, cat) => new { Product = p.Name, Category = cat.Name }).ToList();
            return Ok(result);
        }


        // -------------------- AGGREGATION --------------------

        [HttpGet("Q19")]
        public IActionResult Q19()
        {
            var result = _db.Customers.Count();
            return Ok(result);
        }

        [HttpGet("Q20")]
        public IActionResult Q20()
        {
            var result = _db.orders.Sum(o => o.TotalAmount);
            return Ok(result);
        }

        [HttpGet("Q21")]
        public IActionResult Q21()
        {
            var result = _db.orders.Average(o => o.TotalAmount);
            return Ok(result);
        }

        [HttpGet("Q22")]
        public IActionResult Q22()
        {
            var result = _db.orders.Max(o => o.TotalAmount);
            return Ok(result);
        }

        [HttpGet("Q23")]
        public IActionResult Q23()
        {
            var result = _db.orders.Min(o => o.TotalAmount);
            return Ok(result);
        }


        // -------------------- ANY / ALL / CONTAINS --------------------

        [HttpGet("Q24")]
        public IActionResult Q24()
        {
            var result = _db.orders.Any(o => o.TotalAmount > 5000);
            return Ok(result);
        }

        [HttpGet("Q25")]
        public IActionResult Q25()
        {
            var result = _db.Proudcts.All(p => p.Price > 0);
            return Ok(result);
        }

        [HttpGet("Q26")]
        public IActionResult Q26(string email)
        {
            var result = _db.Customers.Any(c => c.EmailAddress == email);
            return Ok(result);
        }


        // -------------------- DISTINCT / UNION / INTERSECT / EXCEPT --------------------

        [HttpGet("Q27")]
        public IActionResult Q27()
        {
            var result = _db.Proudcts.Select(p => p.Name).Distinct().ToList();
            return Ok(result);
        }

        [HttpGet("Q28")]
        public IActionResult Q28()
        {
            var cairo = _db.customerProfiles 
                           .Include(x => x.Customer)
                           .Where(c => c.Address == "Cairo")
                           .Select(c => c.Customer.Name);

            var giza = _db.customerProfiles
                          .Include(x => x.Customer)
                          .Where(c => c.Address == "Giza")
                          .Select(c => c.Customer.Name);

            var result = cairo.Union(giza).ToList();
            return Ok(result);
        }


        [HttpGet("Q29")]
        public IActionResult Q29()
        {
            var cairoCustomers = _db.customerProfiles
                                    .Include(cp => cp.Customer)
                                    .Where(cp => cp.Address == "Cairo")
                                    .Select(cp => cp.Customer);

            var highSpenders = _db.Customers
                                  .Where(c => c.Orders.Any(o => o.TotalAmount > 1000));

            var result = cairoCustomers.Intersect(highSpenders).ToList();
            return Ok(result);
        }



        [HttpGet("Q30")]
        public IActionResult Q30()
        {
            var cairoCustomers = _db.customerProfiles
                                              .Include(cp => cp.Customer)
                                              .Where(cp => cp.Address == "Cairo")
                                              .Select(cp => cp.Customer);
            var withOrders = _db.Customers.Where(c => c.Orders.Any());

            var result = cairoCustomers.Except(withOrders).ToList();
            return Ok(result);
        }

    }
}
