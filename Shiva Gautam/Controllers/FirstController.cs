using Microsoft.AspNetCore.Mvc;

namespace Shiva_Gautam.Controllers
{
    public class FirstController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
