using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}