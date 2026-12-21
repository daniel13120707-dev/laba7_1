using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using laba7_1.Models; 

namespace laba7_1.Controllers
{
    
    public class ListDemo
    {
        public int ListItemValue { get; set; }
        public string ListItemText { get; set; }
    }

    public class HomeController : Controller
    {
        private List<ListDemo> _listDemo;


        public HomeController()
        {
            _listDemo = new List<ListDemo>
    {
        new ListDemo { ListItemValue = 1, ListItemText = "Минск" },
        new ListDemo { ListItemValue = 2, ListItemText = "Гродно" },
        new ListDemo { ListItemValue = 3, ListItemText = "Брест" }
    };
        }

        public IActionResult Index()
        {
           
            ViewData["Text"] = "Лабораторная работа 7 йоу";

       
            ViewData["Lst"] = new SelectList(_listDemo, "ListItemValue", "ListItemText");

            return View();
        }

        
    }
}
