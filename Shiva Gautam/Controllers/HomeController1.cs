using Microsoft.AspNetCore.Mvc;

namespace Shiva_Gautam.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
