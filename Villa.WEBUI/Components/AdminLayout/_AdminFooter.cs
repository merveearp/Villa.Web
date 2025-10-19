using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Villa.WEBUI.Components.AdminLayout
{
    public class _AdminFooter :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
