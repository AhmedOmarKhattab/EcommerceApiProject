using System.ComponentModel.DataAnnotations.Schema;

namespace GraduationProject.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }    
        public string Description { get; set; } 
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<ProductAttachment> Attachments { get; set; }
    }
}
