using GraduationProject.Enums;
using Session17Api.Models;

namespace GraduationProject.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = $"ORD{DateTime.UtcNow:yyyyMMddHHmm}{Random.Shared.Next(100, 999)}";
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserPhoneNumber { get; set; }
        public string Address { get; set; }
        public decimal TotalCost { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public DeliveryStatus DeliveryStatus { get; set; } = DeliveryStatus.NotDispatched;
        public ICollection<OrderItem> OrderItems { get; set; }
        public AppUser User { get; set; }

    }
}
