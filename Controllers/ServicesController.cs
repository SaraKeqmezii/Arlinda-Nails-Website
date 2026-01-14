using Microsoft.AspNetCore.Mvc;

namespace ArlindaNails.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
