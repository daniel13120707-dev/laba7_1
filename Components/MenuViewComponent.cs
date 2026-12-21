using Microsoft.AspNetCore.Mvc;
using laba7_1.Models;
using System.Collections.Generic;

namespace laba7_1.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private List<MenuItem> _menuItems = new List<MenuItem>
{
    new MenuItem { Controller = "Home", Action = "Index", Text = "Главная" },
    new MenuItem { Controller = "Stub", Action = "AccessDeniedStub", Text = "Каталог", Section = "Каталог" },
    new MenuItem { Controller = "Stub", Action = "AccessDeniedStub", Text = "Администрирование", Section = "Администрирование" }
};

        public IViewComponentResult Invoke()
        {
            var controller = ViewContext.RouteData.Values["controller"]?.ToString();
            var area = ViewContext.RouteData.Values["area"]?.ToString();

            foreach (var item in _menuItems)
            {
                var matchController = controller != null && controller.Equals(item.Controller);
                var matchArea = area != null && area.Equals(item.Area);

                if (matchController || matchArea)
                {
                    item.Active = "active";
                }
                else
                {
                    item.Active = "";
                }
            }
            return View(_menuItems);
        }
    }
}
