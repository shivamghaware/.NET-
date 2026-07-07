using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace endmodule1.Controllers
{
    public class TestController : BaseController
    {
        public IActionResult Index(int? id)
        {
            if (id.HasValue)
            {
                int x = 100;
                int? result = x / id;
                return new ContentResult() { Content = result.ToString(), ContentType = "text/plain" };
            }
            else
            {
                return new ContentResult() { Content = "Hi!", ContentType = "text/plain" };
            }
        }
    }
}
