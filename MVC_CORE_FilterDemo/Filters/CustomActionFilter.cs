using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace MVC_CORE_FilterDemo.Filters
{
    public class CustomActionFilter : Attribute, IActionFilter
    {
        private Stopwatch stopwatch = new();

        public void OnActionExecuting(ActionExecutingContext context)
        {
            stopwatch.Start();
            Console.WriteLine("Before executing Action");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            stopwatch.Stop();
            Console.WriteLine($"After executing Action (Elapsed: {stopwatch.ElapsedMilliseconds} ms)");
        }
    }
}
