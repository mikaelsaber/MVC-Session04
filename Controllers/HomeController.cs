using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemGroup03.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
