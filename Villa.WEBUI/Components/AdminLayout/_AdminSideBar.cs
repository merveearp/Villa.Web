using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Components.AdminLayout
{
    public class _AdminSideBar :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
