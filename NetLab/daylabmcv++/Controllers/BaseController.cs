using Microsoft.AspNetCore.Mvc;
using daylabmcv__.Filters;

namespace daylabmcv__.Controllers
{
    [LogFilter]
    public abstract class BaseController:Controller
    {

    }
}
