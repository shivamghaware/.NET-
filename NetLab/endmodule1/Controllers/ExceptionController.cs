//using Microsoft.AspNetCore.Mvc;
//using System.Diagnostics;

//namespace endmodule1.Controllers
//{
//    public class ExceptionController : BaseController
//    {
//        //[Route("exception/error")]
//        public JsonResult Error()
//        {
//            return new JsonResult("Some Exception occured!");
//        }
//    }
//}


using Microsoft.AspNetCore.Diagnostics; // Required for IExceptionHandlerFeature
using Microsoft.AspNetCore.Mvc;

namespace endmodule1.Controllers
{
    public class ExceptionController : BaseController
    {
        public JsonResult Error()
        {
            // 1. Get the actual error details from the ASP.NET Core features
            var exceptionDetails = HttpContext.Features.Get<IExceptionHandlerFeature>();

            // 2. Default message if nothing is found
            string message = "Some Exception occurred!";

            // 3. If there is an actual exception, extract its real message
            if (exceptionDetails != null)
            {
                message = exceptionDetails.Error.Message;
            }

            // Return the real error message to your browser/Postman
            return new JsonResult(message);
        }
    }
}