using Microsoft.AspNetCore.Mvc;

namespace Cloud_Website.Controllers
{
    public class AboutController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
