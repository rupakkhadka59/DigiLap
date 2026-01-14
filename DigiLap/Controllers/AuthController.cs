using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using DigiLap.Data;
using Microsoft.EntityFrameworkCore;
using DigiLap.Models;
using DigiLap.DTOs;

namespace DigiLap.Controllers
{
    public class AuthController : Controller
    {
        [Route("api/[controller]")]
        [ApiController]
        [Authorize]
         

        public class CartController : ControllerBase
        {
            private readonly ApplicationDbContext _context;
            public CartController(ApplicationDbContext context)
            {
                _context = context;

            }
            private int GetUserId()
            {
                return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            }
            [HttpGet]
            public async Task<IActionResult> GetCart()
            {
                var UserId = GetUserId();
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Category)
                    .FirstOrDefaultAsync(c => c.UserId == UserId);

                if(cart==null)
                {
                    cart = new Cart { userId = UserId };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();
                }
                return Ok(cart);
            }
            [HttpPost("add")]
            public async Task<IActionResult> AddToCart([FromBody] DTOs.AddToCartDto dto)
            {
                var userId=GetUserId();
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
.FirstOrDefaultAsync(c => c.UserId == userId);

                if(cart==null)
                {
                    cart = new Cart { userId = userId };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();
                     
                }
                var product = await _context.Products.FindAsync(dto.ProductId); 
                if(product==null || product.StockQuantity<dto.Quantity)
                {
                    return BadRequest(new { message = "Product not avaialable" });
                }
                var existingItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == dto.ProductId); 

                if(existingItem!=null)

                {
                    existingItem.Quantity += dto.Quantity;

                }
                else
                {
                    var CartItem = new CartItem

                    {
                        CartId = cart.Id,
                        ProductId = dto.ProductId,
                        Quantity = dto.Quantity
                    };
                    _context.CartItems.Add(CartItem);
                }
                cart.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Item added to Cart" });
            }

            [HttpPut("update")]
            public async Task<IActionResult> UpdateCartItem([FromBody]UpdateCartItemDto dto  )
            {
                var userId = GetUserId();
                var cartItem= await _context.CartItems
                    .Include(ci => ci.Cart)
                    .Include(ci=> ci.Product)
                    .FirstOrDefaultAsync(ci=>ci.Id==dto.CartItemId&&)
            }
        }
        
    }
}
