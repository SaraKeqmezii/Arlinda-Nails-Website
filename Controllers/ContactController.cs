using Microsoft.AspNetCore.Mvc;
using ArlindaNails.Models;

namespace ArlindaNails.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactMessage message)
        {
            if (ModelState.IsValid)
            {
                TempData["Success"] = "Mesazhi juaj u dërgua me sukses! Do t'ju përgjigjemi së shpejti.";
                return RedirectToAction("Index");
            }
            
            return View(message);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
