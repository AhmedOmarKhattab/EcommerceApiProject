using GraduationProject.Dtos.OrderDtos;
using GraduationProject.SpecParams;
using Session17Api.Response;

namespace GraduationProject.IServices
{
    public interface IOrderService
    {
        public  Task<ApiResponse> CreateAsync(OrderRequestDto requestDto);
        public Task<ApiResponse> UpdatePaymentStatusAsync(UpdatePaymentStatusDto statusDto);
        public Task<ApiResponse> UpdateDeliveryStatus(UpdateDeliveryStatusDto statusDto);
        public Task<ApiResponse> GetAllAsync(OrderSpecParams specParams);
        public Task<ApiResponse>GetUserOrdersAsync(OrderSpecParams specParams);
        public Task<ApiResponse> GetOrderByIdAsync(string orderNumber );
    }
}
