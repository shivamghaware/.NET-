using Microsoft.AspNetCore.Diagnostics;

namespace endmodule1.Filters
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
