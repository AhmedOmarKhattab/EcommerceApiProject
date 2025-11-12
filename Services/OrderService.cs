using GraduationProject.Dtos.OrderDtos;
using GraduationProject.IServices;
using GraduationProject.Models;
using GraduationProject.SpecParams;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Session17Api.DataAccess;
using Session17Api.Dtos;
using Session17Api.Response;
using System.Security.Claims;

namespace GraduationProject.Services
{
    public class OrderService : IOrderService
    {
        private readonly EcommerceContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICartService _cartService;

        public OrderService(EcommerceContext context
            ,IHttpContextAccessor httpContextAccessor
            ,ICartService cartService)
        {
            this._context = context;
            this._httpContextAccessor = httpContextAccessor;
            this._cartService = cartService;
        }

        public async Task<ApiResponse> CreateAsync(OrderRequestDto requestDto)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // get user cart
            var cartResponse = _cartService.GetCart();
            var cart = cartResponse.Data.Adapt<Cart>();
            // validate product and quantity exists
            var items = new List<OrderItem>();
            foreach(var item in cart.Items)
            {
                var product =await _context.Products.FirstOrDefaultAsync(c => c.Id == item.ProductId);
                if (product == null || product.Quantity < item.Quantity)
                    return new ApiResponse(400, "Product not found or quantity isn't enugph", new { ProductName = item.Name });
                items.Add(new OrderItem()
                {
                    Quantity = item.Quantity,
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    TotalPrice = product.Price * item.Quantity
                });
                product.Quantity-=item.Quantity;
            }

            // create order 
            var orderTotalCost = items.Sum(c => c.TotalPrice);
            var order = new Order()
            {
                Address = requestDto.Address,
                TotalCost = orderTotalCost,
                UserName = requestDto.UserName,
                UserId = userId,
                UserPhoneNumber = requestDto.UserPhoneNumber,
                OrderItems = items,
            };
            await _context.AddAsync(order);
            await _context.SaveChangesAsync();
            _cartService.ClearCart();
            return new ApiResponse(201, null, new { OrderNumber = order.OrderNumber });

        }

        public async Task<ApiResponse> GetAllAsync(OrderSpecParams specParams)
        {

            var query=_context.Orders.AsQueryable();
            if (!string.IsNullOrEmpty(specParams.OrderNumber))
                query = query.Where(o => o.OrderNumber.ToLower().Contains(specParams.OrderNumber.ToLower()));

            if (specParams.PaymentStatus.HasValue)
                query = query.Where(o => o.PaymentStatus == specParams.PaymentStatus);

            if (specParams.DeliveryStatus.HasValue)
                query = query.Where(o => o.DeliveryStatus == specParams.DeliveryStatus);

            var orders = await query.
                 Skip((specParams.PageIndex - 1) * specParams.PageSize)
                .Take(specParams.PageSize)
                .ToListAsync();
            var count = await query.CountAsync();
            var data = orders.Adapt<IReadOnlyList< OrderResponseDto>>();
            var response = new Pagination(specParams.PageSize, specParams.PageIndex, count, data);
            return new ApiResponse(200, null, response);


        }

        public async Task<ApiResponse> GetOrderByIdAsync(string orderNumber)
        {
            var order=await _context.Orders
                .Include(c=>c.OrderItems)
                .FirstOrDefaultAsync(o=>o.OrderNumber== orderNumber);
            if (order == null)
                return new ApiResponse(404);

            var data=order.Adapt<OrderResponseDto>();
            return new ApiResponse(200,null,data);


        }

        public async Task<ApiResponse> GetUserOrdersAsync(OrderSpecParams specParams)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var query = _context.Orders.AsQueryable();
            query=query.Where(c=>c.UserId == userId);

            if (!string.IsNullOrEmpty(specParams.OrderNumber))
                query = query.Where(o => o.OrderNumber.ToLower().Contains(specParams.OrderNumber.ToLower()));

            if (specParams.PaymentStatus.HasValue)
                query = query.Where(o => o.PaymentStatus == specParams.PaymentStatus);

            if (specParams.DeliveryStatus.HasValue)
                query = query.Where(o => o.DeliveryStatus == specParams.DeliveryStatus);

            var orders = await query.
                 Skip((specParams.PageIndex - 1) * specParams.PageSize)
                .Take(specParams.PageSize)
                .ToListAsync();
            var count = await query.CountAsync();
            var data = orders.Adapt<IReadOnlyList< OrderResponseDto>>();
            var response = new Pagination(specParams.PageSize, specParams.PageIndex, count, data);
            return new ApiResponse(200, null,response);


        }

        public async Task<ApiResponse> UpdateDeliveryStatus(UpdateDeliveryStatusDto statusDto)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == statusDto.OrderId);
            if (order == null)
              return new ApiResponse(404);
            order.DeliveryStatus = statusDto.DeliveryStatus;
            await _context.SaveChangesAsync();
            return new ApiResponse(200, "Updated Successfully");
        }

        public async Task<ApiResponse> UpdatePaymentStatusAsync(UpdatePaymentStatusDto statusDto)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == statusDto.OrderId);
            if (order == null)
                return new ApiResponse(404);
            order.PaymentStatus = statusDto.PaymentStatus;
            await _context.SaveChangesAsync();
            return new ApiResponse(200, "Updated Successfully");
        }
    }
}
