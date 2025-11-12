using Session17Api.Helpers.Emails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session17Api.IServices
{
    public interface IEmailService
    {

        public Task SendEmail(IEmailStructure emailStructure);


    }
}
