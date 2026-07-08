using labpractice2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using labpractice2.Filters;

namespace labpractice2.Controllers
{

    [LogFilter]
    public class HomeController : Controller
    {
        MyDbContext db =new  MyDbContext();

        public IActionResult Index()
        {
            return View(db.Emps.ToList());
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Emp e)
        {
            db.Emps.Add(e);
            db.SaveChanges();
            return Redirect("/home/index");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
                return View(db.Emps.Find(id));
        }

        [HttpPost]
        public IActionResult Edit(Emp e)
        {
            if (!ModelState.IsValid)
            {
                string firsterror = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();

                ViewBag.errMsg = firsterror ?? "Invalid details";
                return View(e);
            }

            Emp emptbu = db.Emps.Find(e.Id);
            emptbu.Name = e.Name;
            emptbu.Address = e.Address;
            emptbu.Dob = e.Dob;
            db.SaveChanges();
            return Redirect("/home/index");
        }

        [HttpGet]
        public IActionResult Remove(int id)
        {
            Emp emp = db.Emps.Find(id);
            db.Emps.Remove(emp);
            db.SaveChanges();
            return Redirect("/home/index");
        }

        [HttpGet]
        public IActionResult Name()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Name(String Name1)
        {
            var emps = db.Emps.Where((emp) => emp.Name.Contains(Name1)).ToList();

            return View("Index", emps);
        }


        [HttpGet]
        public IActionResult SortByName()
        {
            var emps = db.Emps.OrderBy((e) => e.Name).ToList();
            return View("Index",emps);
        }

        [HttpGet]
        public IActionResult SortByIdDesc()
        {
            var emps = db.Emps.OrderByDescending(e => e.Id).ToList();
            return View("Index", emps);
        }
    }
}
