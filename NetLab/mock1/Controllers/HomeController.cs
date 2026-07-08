using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace mock1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
