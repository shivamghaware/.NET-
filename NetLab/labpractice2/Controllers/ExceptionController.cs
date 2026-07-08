using labpractice2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace labpractice2.Controllers
{
    public class ExceptionController : Controller
    {
        public IActionResult Error()
        {
            return View();
        }
    }
}
