using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult _UILayout()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
