using Microsoft.AspNetCore.Mvc;
using ContactForm.Models;

namespace ContactForm.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Success", model);
            }

            return View("Index", model);
        }

        [HttpGet]
        public IActionResult Success(ContactViewModel model)
        {
            return View(model);
        }
    }
}
