using Microsoft.AspNetCore.Mvc;

namespace MVC02.Controllers
{
    public class AcountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        public IActionResult login()
        {
            return View();
        }
    }
}
