using GraduationProject.Dtos.CartDtos;
using GraduationProject.IServices;
using GraduationProject.Models;
using Mapster;
using Microsoft.Extensions.Caching.Memory;
using Session17Api.Response;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GraduationProject.Services
{
    public class CartService:ICartService
    {
        private readonly IMemoryCache _cache;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TimeSpan _cartExpiration = TimeSpan.FromHours(72);

        public CartService(IMemoryCache cache,IHttpContextAccessor httpContextAccessor)
        {
            _cache = cache;
            this._httpContextAccessor = httpContextAccessor;
        }

        private string GetCacheKey(string userId) => $"cart_{userId}";

        public ApiResponse AddToCart( CartItemDto item)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = GetCart();
            var cart = data.Data.Adapt<Cart>();
            var existingItem = cart.Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                cart.Items.Add(item.Adapt<CartItem>());
            }

            _cache.Set(GetCacheKey(userId), cart, _cartExpiration);
            return new ApiResponse(201, "Added Successfully");
        }

        public ApiResponse GetCart()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!_cache.TryGetValue(GetCacheKey(userId), out Cart cart))
            {
                cart = new Cart { UserId = userId };
                _cache.Set(GetCacheKey(userId), cart, _cartExpiration);
            }
            var data= cart.Adapt<CartDetailsDto>();
            return new ApiResponse(200, null, data);
             
        }

        public ApiResponse UpdateQuantity( UpdateItemQuantityDto quantityDto)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = GetCart();
            var cart= data.Data.Adapt<Cart>();
            var item = cart.Items.FirstOrDefault(x => x.ProductId == quantityDto.ProductId);

            if (item != null)
            {
                if (quantityDto.Quantity <= 0)
                {
                    cart.Items.Remove(item);
                }
                else
                {
                    item.Quantity = quantityDto.Quantity;
                }
                _cache.Set(GetCacheKey(userId), cart, _cartExpiration);
            }
                return new ApiResponse(200, "Updated Successfully", data);
        }

        public ApiResponse RemoveFromCart( int productId)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = GetCart();
            var cart = data.Data.Adapt<Cart>();

            var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                cart.Items.Remove(item);
                _cache.Set(GetCacheKey(userId), cart, _cartExpiration);
                return new ApiResponse(202,null);
            }
            return new ApiResponse(404,"Product not found");

        }
        public ApiResponse ClearCart( )  {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _cache.Remove(GetCacheKey(userId));
            return new ApiResponse(202, "Cleared Succssfully");
        }
    }
}
