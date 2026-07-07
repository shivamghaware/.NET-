using daylabmcv__.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace daylabmcv__.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("policy1")]
    public class EmpsController : ControllerBase
    {
        IacsdContext db = new IacsdContext();

        // GET: api/<ValuesController>
        [HttpGet]
        public IEnumerable<Employee> Get()
        {
            return db.Employees.ToList();
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public Employee Get(int id)
        {
            return db.Employees.Find(id);
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] Employee emp)
        {
            db.Employees.Add(emp);
            db.SaveChanges();
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Employee emp)
        {
            Employee empToBeChanged= db.Employees.Find(id);
            empToBeChanged.Name = emp.Name;
            empToBeChanged.Address = emp.Address;
            db.SaveChanges();
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Employee empTBD = db.Employees.Find(id);
            db.Employees.Remove(empTBD);
            db.SaveChanges();
        }
    }
}
