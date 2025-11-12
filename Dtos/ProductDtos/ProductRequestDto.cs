using System.ComponentModel.DataAnnotations;

namespace GraduationProject.Dtos.ProductDtos
{
    public class ProductRequestDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public decimal Price { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
        public IFormFile? ImageUrl { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
