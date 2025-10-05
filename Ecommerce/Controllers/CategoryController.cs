using Ecommerce.Dto;
using Ecommerce.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CategoryController(AppDbContext db) 
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult Get() 
        {
        var r=_db.Categories.Select(x=>new GetCategoryDto
        {
       Name = x.Name,
       Description=x.Description,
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
            var r = _db.Categories.Where(x=>x.Id==id).Select(c=>new GetCategoryDto
            {
                Description = c.Description,
                Name=c.Name,
            }).FirstOrDefault();
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);
        }
        [HttpGet("{name:alpha}")]
        public IActionResult GetById(string name)
        {
            var r = _db.Categories.FirstOrDefault(x=>x.Name==name);
            if (r == null)
            {
                return NotFound();
            }
            return Ok(r);
        }
        [HttpPost]
        public IActionResult AddCategory(Category category)
        {
            if (category == null) 
            {
                return BadRequest();
            
            }
            if (!ModelState.IsValid) {
            
            return BadRequest();
            }
            _db.Categories.Add(category);
            _db.SaveChanges();
            return Ok(category);


        }
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(Category category, int id) 
        {
            var r = _db.Categories.Find(id);
            if(r == null)
            {
                return NotFound();
            }
        r.Description = category.Description;
            r.Name = category.Name;
            _db.Categories.Update(r);
            _db.SaveChanges();
            return Ok(category);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id) 
        {
        var r= _db.Categories.Find(id);
            if (r == null)
            {  return NotFound();}

            _db.Categories.Remove(r);
            _db.SaveChanges();
            return Ok(r);
        
        }
    }
}
