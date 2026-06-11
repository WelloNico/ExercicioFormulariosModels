using Microsoft.AspNetCore.Mvc;

namespace ExFormulariosModels.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
