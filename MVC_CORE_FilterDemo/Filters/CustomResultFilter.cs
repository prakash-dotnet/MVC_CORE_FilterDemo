using Microsoft.AspNetCore.Mvc.Filters;

namespace MVC_CORE_FilterDemo.Filters
{
    public class CustomResultFilter : Attribute, IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            Console.WriteLine("Before rendering Result");
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            Console.WriteLine("After rendering Result");
        }
    }
}
