
using Session17Api.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Errors
{
    public class ApiExceptionErrorResponse : ApiResponse
    {
        public string? Details { get; set; }
        public ApiExceptionErrorResponse(int statuscode, string errormessage = null
            , string? details = null) : base(statuscode, errormessage)
        {

            Details = details;

        }
    }
}
