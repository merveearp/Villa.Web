using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Components.AdminLayout
{
    public class _AdminScripts :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
