using _000mvcdemo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _000mvcdemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }    

        public IActionResult GetData()
        {
            return new JsonResult(new Emp { No=2,Name="shivam",Address="pune"});
        }
    }

    public class MainController : Controller
    {
        IacsdContext iacsdContext = new IacsdContext();
        public IActionResult hello()
        {
            return new JsonResult("hii");
        }

        public IActionResult Emps()
        {
            var result = iacsdContext.Employees.ToList();
            return View(result);
        }
    }

    public class Emp
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }
}
