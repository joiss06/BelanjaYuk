using Microsoft.AspNetCore.Mvc;
using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;

namespace BelanjaYuk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TransactionController(AppDbContext context) => _context = context;

        [HttpGet] public IActionResult GetAll() => Ok(_context.TrBuyerTransactions.ToList());
        [HttpGet("{id}")] public IActionResult Get(string id)
        {
            var data = _context.TrBuyerTransactions.Find(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost] public IActionResult Create([FromBody] TrBuyerTransaction input)
        {
            input.IdBuyerTransaction = Guid.NewGuid().ToString();
            _context.TrBuyerTransactions.Add(input);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = input.IdBuyerTransaction }, input);
        }

        [HttpPut("{id}")] public IActionResult Update(string id, [FromBody] TrBuyerTransaction input)
        {
            var data = _context.TrBuyerTransactions.Find(id);
            if (data is null) return NotFound();
            data.FinalPrice = input.FinalPrice;
            data.Rating = input.Rating;
            data.RatingComment = input.RatingComment;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")] public IActionResult Delete(string id)
        {
            var data = _context.TrBuyerTransactions.Find(id);
            if (data is null) return NotFound();
            _context.TrBuyerTransactions.Remove(data);
            _context.SaveChanges();
            return NoContent();
        }
    }
}