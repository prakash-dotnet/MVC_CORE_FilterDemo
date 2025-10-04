using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MVC_CORE_FilterDemo.Filters
{
    public class CustomExceptionFilter : Attribute, IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {

            if (context.Exception is DivideByZeroException)
            {
                // Log message (optional)
                Console.WriteLine("DivideByZeroException caught by CustomExceptionFilter!");

                // Customize the response
                context.Result = new ContentResult
                {
                    Content = "Oops! Division by zero is not allowed.",
                    ContentType = "text/html",
                    StatusCode = 500
                };
                context.ExceptionHandled = true;
            }
            else
            {
                // Handle other exceptions generically
                context.Result = new ContentResult
                {
                    Content = "An unexpected error occurred: " + context.Exception.Message,
                    ContentType = "text/html",
                    StatusCode = 500
                };
                context.ExceptionHandled = true;
            }
        }
    }
}
