using GraduationProject.Dtos.CartDtos;
using GraduationProject.Models;
using Session17Api.Response;

namespace GraduationProject.IServices
{
    public interface ICartService
    {
        ApiResponse AddToCart( CartItemDto item);
        ApiResponse GetCart();
        ApiResponse UpdateQuantity(UpdateItemQuantityDto quantityDto);
        ApiResponse RemoveFromCart( int productId);
        ApiResponse ClearCart();
    }
}
