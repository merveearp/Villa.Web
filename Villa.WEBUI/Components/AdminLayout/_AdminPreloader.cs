using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Components.AdminLayout
{
    public class _AdminPreloader : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
