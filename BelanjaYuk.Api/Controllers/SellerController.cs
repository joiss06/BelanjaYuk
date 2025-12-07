using Microsoft.AspNetCore.Mvc;
using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;

namespace BelanjaYuk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SellerController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SellerController(AppDbContext context) => _context = context;

        [HttpGet] public IActionResult GetAll() => Ok(_context.MsUserSellers.ToList());
        [HttpGet("{id}")] public IActionResult Get(string id)
        {
            var data = _context.MsUserSellers.Find(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost] public IActionResult Create([FromBody] MsUserSeller input)
        {
            input.IdUserSeller = Guid.NewGuid().ToString();
            _context.MsUserSellers.Add(input);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = input.IdUserSeller }, input);
        }

        [HttpPut("{id}")] public IActionResult Update(string id, [FromBody] MsUserSeller input)
        {
            var data = _context.MsUserSellers.Find(id);
            if (data is null) return NotFound();
            data.SellerName = input.SellerName;
            data.SellerDesc = input.SellerDesc;
            data.Address = input.Address;
            data.PhoneNumber = input.PhoneNumber;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")] public IActionResult Delete(string id)
        {
            var data = _context.MsUserSellers.Find(id);
            if (data is null) return NotFound();
            _context.MsUserSellers.Remove(data);
            _context.SaveChanges();
            return NoContent();
        }
    }
}