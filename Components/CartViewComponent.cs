using Microsoft.AspNetCore.Mvc;

namespace laba7_1.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
