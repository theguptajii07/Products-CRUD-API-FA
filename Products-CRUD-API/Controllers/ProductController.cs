using Microsoft.AspNetCore.Mvc;
using Products_CRUD_API.Data;
using Products_CRUD_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Products_CRUD_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductsDB>>> GetProductsDB()
        {
            return await _context.ProductsDB.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<ProductsDB>> CreateProduct(ProductsDB product)
        {
            {
                _context.ProductsDB.Add(product);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetProductsDB), new { id = product.Id }, product);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductsDB product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }
            
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Changes Done.");
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteProduct(int Id)
        {
            var product = await _context.ProductsDB.FindAsync(Id);
            if (product == null)
                return NotFound();

            _context.ProductsDB.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
