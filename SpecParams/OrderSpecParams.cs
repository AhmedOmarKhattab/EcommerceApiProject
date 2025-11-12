using GraduationProject.Enums;

namespace GraduationProject.SpecParams
{
    public class OrderSpecParams
    {
        private const int MaxSize = 15;

        private int pagesize = 5;
        public int PageIndex { set; get; } = 1;
        public int PageSize
        {
            get { return pagesize; }
            set { pagesize = value > MaxSize ? MaxSize : value; }
        }
        public string? OrderNumber { set; get; }
        public PaymentStatus? PaymentStatus { set; get; }
        public DeliveryStatus? DeliveryStatus { set; get; }
    }
}
