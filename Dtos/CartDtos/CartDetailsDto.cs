using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Dtos.CartDtos
{
    public class CartDetailsDto
    {
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }
}
