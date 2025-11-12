using MimeKit.Tnef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Dtos.CartDtos
{
    public class UpdateItemQuantityDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
