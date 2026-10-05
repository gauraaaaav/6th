using Microsoft.AspNetCore.Mvc;

namespace Lab18.Controllers
{
    public class SessionDemoController : Controller
    {
        private const string UserNameKey = "UserName";
        private const string VisitKey = "VisitCount";

        // PAGE 1
        [HttpGet]
        public IActionResult SetName()
        {
            ViewBag.Current = HttpContext.Session.GetString(UserNameKey);
            return View();
        }

        [HttpPost]
        public IActionResult SetName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                ModelState.AddModelError("", "Please enter a name.");
                return View();
            }

            HttpContext.Session.SetString(UserNameKey, userName.Trim());   // STORE
            HttpContext.Session.SetInt32(VisitKey, 0);
            return RedirectToAction(nameof(Welcome));
        }

        // PAGE 2
        public IActionResult Welcome()
        {
            var name = HttpContext.Session.GetString(UserNameKey);         // RETRIEVE
            if (name == null)
                return RedirectToAction(nameof(SetName));

            int visits = (HttpContext.Session.GetInt32(VisitKey) ?? 0) + 1;
            HttpContext.Session.SetInt32(VisitKey, visits);

            ViewBag.UserName = name;
            ViewBag.Visits = visits;
            ViewBag.SessionId = HttpContext.Session.Id;
            return View();
        }

        public IActionResult Clear()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(SetName));
        }
    }
}