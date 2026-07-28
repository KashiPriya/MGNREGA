using Microsoft.AspNetCore.Mvc;

namespace MGNREGA.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "Entry");

        [Route("/Home/Error")]
        public IActionResult Error() => View();
    }
}
