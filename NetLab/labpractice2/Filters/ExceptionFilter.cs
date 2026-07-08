using Microsoft.AspNetCore.Diagnostics;

namespace labpractice2.Filters
{
    public class ExceptionFilter : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            httpContext.Response.Redirect("/exception/error");
            return new ValueTask<bool>(true);
        }
    }
}
