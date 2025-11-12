using GraduationProject.Enums;

namespace GraduationProject.Dtos.OrderDtos
{
    public class UpdateDeliveryStatusDto
    {
        public int OrderId { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; }
    }
}
