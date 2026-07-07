using endmodule1.Models;
using Microsoft.AspNetCore.Mvc;
using endmodule1.Filters;
using System.Reflection.Metadata.Ecma335;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace endmodule1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [LogFilter]
    public class EmpController : ControllerBase
    {
        MyDbContext db = new MyDbContext();

        // GET: api/<EmpController>
        [HttpGet]
        public IEnumerable<Employee> Get()
        {
            return db.Employees.ToList();
        }

        // GET api/<EmpController>/5
        [HttpGet("{id}")]
        public Employee Get(int? id)
        {
            return db.Employees.Find(id);
        }

        // POST api/<EmpController>
        [HttpPost]
        public void Post([FromBody] Employee emp)
        {
            db.Add(emp);
            db.SaveChanges();
        }

        // PUT api/<EmpController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Employee emp)
        {
            Employee empTBU = db.Employees.Find(id);
            empTBU.Name = emp.Name;
            empTBU.Address = emp.Address;
            db.SaveChanges();
        }

        // DELETE api/<EmpController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Employee empTBD = db.Employees.Find(id);
            db.Remove(empTBD);
            db.SaveChanges();
        }


        // GET: api/Emp/NewYork
        [HttpGet("address/{address1}")]
        public IEnumerable<Employee> GetByAddress(string address1)
        {
            // 1. If the input is empty, return everything
            if (string.IsNullOrEmpty(address1))
            {
                return db.Employees.ToList();
            }

            // 2. Filter directly in the database, then turn into a list
            return db.Employees
                     .Where(emp => emp.Address.Contains(address1))
                     .ToList();
        }


        // GET: api/<EmpController>
        [HttpGet("name/{name1?}")]
        public IEnumerable<Employee> GetByName(string? name1)
        {
            if (String.IsNullOrEmpty(name1)){
                return db.Employees.ToList();
            }

            List<Employee> result = db.Employees.Where((emp) => emp.Name.Contains(name1)).ToList();

            return result;
        }
    }
}
