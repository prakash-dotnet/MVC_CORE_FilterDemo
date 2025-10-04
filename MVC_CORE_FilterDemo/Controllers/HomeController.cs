using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_CORE_FilterDemo.Models;
using MVC_CORE_FilterDemo.Filters;


namespace MVC_CORE_FilterDemo.Controllers
{
    //Uncomment the following one by one and test this
   //  [CustomAuthFilter]
   //  [CustomActionFilter]
   //  [CustomResultFilter]
   // [CustomExceptionFilter]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
       
        public IActionResult Index()
        {
            // Exception Filter Demo
            int x = 10;
            int y = 0;

            // This will trigger DivideByZeroException
            int result = x / y;

            return Content($"Result: {result}"); //
            //Click on Continue to See Message from Exception Filter 
           return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
