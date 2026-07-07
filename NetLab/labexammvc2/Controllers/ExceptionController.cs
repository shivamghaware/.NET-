using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace labexammvc2.Controllers
{
    public class ExceptionController : Controller
    {
        public IActionResult Error()
        {
            return View();
        }
    }
}
