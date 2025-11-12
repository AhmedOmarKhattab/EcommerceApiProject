using Microsoft.AspNetCore.Identity;

namespace Session17Api.Models
{
    public class AppUser:IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
