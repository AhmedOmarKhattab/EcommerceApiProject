using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Session17Api.Response;

namespace BrightMinds.Api.Controllers
{
    [Route("errors/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorsController : ControllerBase
    {
        public ActionResult Error(int code)
        {

            if (code < 400 || code > 599)
            {
                code = StatusCodes.Status500InternalServerError;
            }

            return new ObjectResult(new ApiResponse(code)) { StatusCode = code };

        }
    }
}
