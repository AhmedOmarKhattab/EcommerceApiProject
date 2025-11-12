using GraduationProject.Enums;

namespace GraduationProject.Dtos.OrderDtos
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = $"ORD{DateTime.UtcNow:yyyyMMddHHmm}{Random.Shared.Next(100, 999)}";
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserPhoneNumber { get; set; }
        public string Address { get; set; }
        public decimal TotalCost { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; }
        public IReadOnlyList<OrderItemResponseDto> OrderItems { get; set; }
    }
}
