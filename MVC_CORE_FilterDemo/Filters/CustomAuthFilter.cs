using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MVC_CORE_FilterDemo.Filters
{
    public class CustomAuthFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var isAuthorized = false; // you can check cookie, token, etc.

            if (!isAuthorized)
            {
                context.Result = new ContentResult
                {
                    Content = "Authorization Failed: You are not authorized to access this page."
                };
            }
        }
    }
}
