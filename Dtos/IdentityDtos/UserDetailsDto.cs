using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Session17Api.Dtos.IdentityDtos
{
     public class UserDetailsDto
    {
        public string Id { get; set; } 
 
        public string DisplayName { get; set; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
     
        public string Mobile { get; set; }
     
        public string ImageCover { get; set; }
        public string Email { get; set; }
        public IEnumerable<string> Roles { get; set; }
        //public string Token { get; set; }
    }
}
