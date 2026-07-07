using Microsoft.AspNetCore.Mvc;
using daylabmcv__.Loggers;
using Microsoft.AspNetCore.Cors;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace daylabmcv__.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {

        // POST api/<LogController>
        [EnableCors("policy1")]
        [HttpPost]
        public void Post([FromBody] string message)
        {
            Logger.CurrentLogger.log(message);
        }
    }
}
