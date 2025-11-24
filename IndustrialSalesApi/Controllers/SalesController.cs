using IndustrialSalesApi.Data;
using IndustrialSalesApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IndustrialSalesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sale>>> GetAll()
        {
            return await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.OrderDate)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Sale>> Get(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return NotFound();

            return sale;
        }

        [HttpPost]
        public async Task<ActionResult<Sale>> Create(Sale sale)
        {
            var product = await _context.Products.FindAsync(sale.ProductId);
            if (product == null)
                return BadRequest("Unknown product");

            sale.TotalAmount = sale.Quantity * product.Price;

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = sale.Id }, sale);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Sale sale)
        {
            if (id != sale.Id)
                return BadRequest();

            var product = await _context.Products.FindAsync(sale.ProductId);
            if (product == null)
                return BadRequest("Unknown product");

            sale.TotalAmount = sale.Quantity * product.Price;

            _context.Entry(sale).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Sales.Any(s => s.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
                return NotFound();

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
