using System.ComponentModel.DataAnnotations;

namespace GraduationProject.Dtos.ProductDtos
{
    public class ProductAttachmentRequestDto
    {
        [Required]
        public IFormFile AttachmentUrl { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        public int ProductId { get; set; }
    }
}
