using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Controllers
{
    public class AdminController : Controller
    {
        public async Task<IActionResult> _AdminLayout()
        {
            return View();
        }
    }
}
