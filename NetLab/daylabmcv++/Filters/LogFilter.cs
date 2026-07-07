using daylabmcv__.Loggers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace daylabmcv__.Filters
{
    public class LogFilter:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Logger.CurrentLogger.log($"{DateTime.Now.ToString()}: {context.HttpContext.Request.Path} call is being called");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Logger.CurrentLogger.log($"{DateTime.Now.ToString()}: {context.HttpContext.Request.Path} call has been called");
        }

        public override void OnResultExecuting(ResultExecutingContext context)
        {
            Logger.CurrentLogger.log($"{DateTime.Now.ToString()}: {context.HttpContext.Request.Path} view is been processing");
        }

        public override void OnResultExecuted(ResultExecutedContext context)
        {
            Logger.CurrentLogger.log($"{DateTime.Now.ToString()}: {context.HttpContext.Request.Path} view has been processed");
        }
    }
}
