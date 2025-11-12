namespace GraduationProject.SpecParams
{
    public class ProductSpecParams
    {
        private const int MaxSize = 15;

        private int pagesize = 5;
        public int PageIndex { set; get; } = 1;
        public int PageSize
        {
            get { return pagesize; }
            set { pagesize = value > MaxSize ? MaxSize : value; }
        }
        public string? SearchName { set; get; }
        public int? CategoryId { set; get; }
    }
}
