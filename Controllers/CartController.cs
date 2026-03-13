using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Data;
using ECommerceAPI.Models;

namespace ECommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCart()
        {
            return Ok(_context.Carts.ToList());
        }

        [HttpPost]
        public IActionResult AddToCart(Cart cart)
        {
            _context.Carts.Add(cart);
            _context.SaveChanges();
            return Ok(cart);
        }
    }
}