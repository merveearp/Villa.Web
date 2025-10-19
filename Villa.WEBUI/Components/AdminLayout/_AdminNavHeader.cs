using Microsoft.AspNetCore.Mvc;

namespace Villa.WEBUI.Components.AdminLayout
{
    public class _AdminNavHeader : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
