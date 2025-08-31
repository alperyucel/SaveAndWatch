using Microsoft.AspNetCore.Mvc;

namespace SaveAndWatch.MVC.Controllers
{
    public class CelebritiesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Failed()
        {
            return View();
        }
    }
}
