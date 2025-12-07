using Microsoft.AspNetCore.Mvc;
using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;

namespace BelanjaYuk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context) => _context = context;

        [HttpGet] public IActionResult GetAll() => Ok(_context.MsProducts.ToList());
        [HttpGet("{id}")] public IActionResult Get(string id)
        {
            var data = _context.MsProducts.Find(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost] public IActionResult Create([FromBody] MsProduct input)
        {
            input.IdProduct = Guid.NewGuid().ToString();
            _context.MsProducts.Add(input);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = input.IdProduct }, input);
        }

        [HttpPut("{id}")] public IActionResult Update(string id, [FromBody] MsProduct input)
        {
            var data = _context.MsProducts.Find(id);
            if (data is null) return NotFound();
            data.ProductName = input.ProductName;
            data.ProductDesc = input.ProductDesc;
            data.Price = input.Price;
            data.DiscountProduct = input.DiscountProduct;
            data.Qty = input.Qty;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")] public IActionResult Delete(string id)
        {
            var data = _context.MsProducts.Find(id);
            if (data is null) return NotFound();
            _context.MsProducts.Remove(data);
            _context.SaveChanges();
            return NoContent();
        }
    }
}