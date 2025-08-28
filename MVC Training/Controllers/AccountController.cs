using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Training.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login(string UserName, string Password)
        {
            if (UserName == "ManoP" && Password == "123")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else
                return RedirectToAction("InvalidLogin");
        }


        public ActionResult InvalidLogin()
        {
            return View();
        }
    }
}