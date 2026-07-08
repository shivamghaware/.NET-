using labexammvc2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace labexammvc2.Controllers
{
    public class HomeController : Controller
    {
        MyDbContext db = new MyDbContext();

        //[HttpGet]
        //public IActionResult Index()
        //{
        //    return View(db.Employees.ToList());
        //}


        public IActionResult Index()
        {
            // Fetching employees sorted by Name alphabetically
            var employees = db.Employees.OrderBy(e => e.Name).ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                // Grab the first error message from the validation attributes
                var firstError = ModelState.Values
                                            .SelectMany(v => v.Errors)
                                            .Select(e => e.ErrorMessage)
                                            .FirstOrDefault();

                ViewBag.ErrorMessage = firstError ?? "Invalid Details";
                return View(emp);
            }


            db.Employees.Add(emp);
            db.SaveChanges();
            return Redirect("/home/index");
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            return View(db.Employees.Find(id));
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                var firstMsg = ModelState.Values.SelectMany((v) => v.Errors).Select((e) => e.ErrorMessage).FirstOrDefault();


                ViewBag.ErrorMsg = firstMsg ?? "Invalid Details";

                return View(emp);
            }

            Employee empTBU=db.Employees.Find(emp.Id);
            empTBU.Name = emp.Name;
            empTBU.Address = emp.Address;
            db.SaveChanges();
            return Redirect("/home/index");
        }


        [HttpGet]
        public IActionResult Remove(int? id)
        {
            Employee emp = db.Employees.Find(id);
            db.Employees.Remove(emp);
            db.SaveChanges();
            return Redirect("/home/index");
        }


        [Route("home/address/{nameTF}")]
        public IActionResult Address(string nameTF)
        {
            var emps = db.Employees
             .Where(emp =>
                 !string.IsNullOrEmpty(emp.Name) &&
                 !string.IsNullOrEmpty(nameTF) &&
                 emp.Name.Contains(nameTF))
             .ToList();

            return View("Index",emps);
        }


    }
}
