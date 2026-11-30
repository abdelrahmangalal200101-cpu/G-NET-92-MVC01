namespace WebApplication1.MiddleWares
{
    public class MyMiddleWare
    {
        private readonly RequestDelegate _next;

        public MyMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Before Custom Middleware");
            await _next(context);
            Console.WriteLine("After Custom Middleware");

        }
    }
}
