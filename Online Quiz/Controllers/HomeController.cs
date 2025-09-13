using Microsoft.AspNetCore.Mvc;

namespace Online_Quiz.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

