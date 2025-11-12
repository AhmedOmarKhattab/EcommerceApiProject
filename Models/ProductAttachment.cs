namespace GraduationProject.Models
{
    public class ProductAttachment
    {
        public int Id { get; set; }
        public string AttachmentUrl { get; set; }
        public string Type { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
