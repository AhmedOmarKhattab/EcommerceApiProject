using GraduationProject.Dtos.CartDtos;
using GraduationProject.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GraduationProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            this._cartService = cartService;
        }
        [HttpGet]
        public async Task<ActionResult>GetUserCart()
        {
            var result=_cartService.GetCart();
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult>AddToCart(CartItemDto cartItemDto)
        {
            var result = _cartService.AddToCart(cartItemDto);
            return Ok(result);
        }
        [HttpDelete("{productId}")]
        public async Task<ActionResult>DeleteFromCart(int productId)
        {
            var result=_cartService.RemoveFromCart(productId);
            if(result.StatusCode==404)
                return NotFound(result);
            return Ok(result);
        }
        [HttpPut("updateQuantity")]
        public async Task<ActionResult>UpdateQuantity(UpdateItemQuantityDto quantityDto)
        {
            var result = _cartService.UpdateQuantity(quantityDto);
            return Ok(result);
        }
        [HttpDelete("clear")]
        public async Task<ActionResult> ClearCart()
        {
            var result = _cartService.ClearCart();
            if (result.StatusCode == 404)
                return NotFound(result);
            return Ok(result);
        }
    }
}
