using GraduationProject.Enums;

namespace GraduationProject.Dtos.OrderDtos
{
    public class UpdatePaymentStatusDto
    {
        public int OrderId { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
    }
}
