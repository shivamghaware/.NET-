using Microsoft.AspNetCore.Mvc;
using daylabmcv__.Models;
using Microsoft.Identity.Client;

namespace daylabmcv__.Controllers
{

    public class HomeController : BaseController
    {
        IacsdContext db = new IacsdContext();
        public IActionResult Index()
        {

            return View(db.Employees.ToList());

            //Loggers.Logger.CurrentLogger().log("hello");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            db.Employees.Add(emp);
            db.SaveChanges();
            return Redirect("/home/index");
        }

        [HttpGet]
        public IActionResult Edit(int? Id)
        {
            Employee emp=db.Employees.Find(Id);
            db.SaveChanges();
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee empUpdated)
        {
            Employee emp= db.Employees.Find(empUpdated.Id);
            emp.Name = empUpdated.Name;
            emp.Address = empUpdated.Address;
            db.SaveChanges();
            return Redirect("/home/index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            Employee tbdEmp = db.Employees.Find(id);
            db.Employees.Remove(tbdEmp);
            db.SaveChanges();
            return Redirect("/home/index");
        }


    }
}
