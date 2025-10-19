using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Components.AdminLayout
{
    public class _AdminHeader :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
