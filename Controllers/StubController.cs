using Microsoft.AspNetCore.Mvc;

namespace laba7_1.Controllers
{
    public class StubController : Controller
    {
        public IActionResult AccessDeniedStub(string section = "раздел")
        {
            ViewData["Section"] = section; 
            return View();
        }
    }
}
