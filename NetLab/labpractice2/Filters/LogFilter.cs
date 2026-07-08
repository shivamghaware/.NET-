using labpractice2.Loggers;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace labpractice2.Filters
{
    public class LogFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} is being Called");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} has been Called");
        }

        public override void OnResultExecuting(ResultExecutingContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} is being rendered");
        }

        public override void OnResultExecuted(ResultExecutedContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} has been rendered");
        }
    }
}
