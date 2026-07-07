using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using endmodule1.Filters;

namespace endmodule1.Controllers
{
    public class HomeController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
