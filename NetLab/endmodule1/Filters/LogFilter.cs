using Microsoft.AspNetCore.Mvc.Filters;

namespace endmodule1.Filters
{
    public class LogFilter:ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} call  is complete");
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} is being Called");
        }

        public override void OnResultExecuting(ResultExecutingContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} view will be processed");
        }

        public override void OnResultExecuted(ResultExecutedContext context)
        {
            Loggers.Logger.CurrentLogger.log($"{context.HttpContext.Request.Path} view has been processed");
        }
    }
}
