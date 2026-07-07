using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using endmodule1.Filters;

namespace endmodule1.Controllers
{

    [LogFilter]
    public abstract class BaseController : Controller
    {
    }
}
