using System.ComponentModel.DataAnnotations;

namespace GraduationProject.Dtos.OrderDtos
{
    public class OrderRequestDto
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        [Phone]
        public string UserPhoneNumber { get; set; }
        [Required]
        public string Address { get; set; }
    }
}
