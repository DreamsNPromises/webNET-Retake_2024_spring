using IO.Swagger.Models;
using Newtonsoft.Json;

namespace WebBackend_2024_Med_System.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionMessageAsync(context, ex).ConfigureAwait(false);
            }
        }

        private static Task HandleExceptionMessageAsync(HttpContext context, Exception exception)
        {
            try
            {
                var statusCode = exception.Data.Keys.Cast<string>().Single();
                var statusMessage = exception.Data[statusCode]?.ToString();
                var result = JsonConvert.SerializeObject(new ResponseModel
                {
                    Status = statusCode,
                    Message = statusMessage
                });
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = int.Parse(statusCode);
                return context.Response.WriteAsync(result);
            }
            catch (Exception ex)
            {
                var result = JsonConvert.SerializeObject(new ResponseModel
                {
                    Status = StatusCodes.Status500InternalServerError.ToString(),
                    Message = ex.Message
                });
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                return context.Response.WriteAsync(result);
            }
        }
    }
}
