using Microsoft.AspNetCore.Mvc;

namespace WebApplicationBusiness.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
