
using Microsoft.AspNetCore.Identity;
using Session17Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session17Api.IServices
{
    public interface ITokenService
    {
        public Task<string> GenerateToken(AppUser user);
    }
}
