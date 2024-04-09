namespace WebBackend_2024_Med_System.Middleware
{
    public static class ExceptionHandler
    {
        public static void UseExceptionHandlerMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
