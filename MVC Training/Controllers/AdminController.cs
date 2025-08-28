using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Training.Controllers
{
    public class AdminController : Controller
    {
        // GET: Dashboard
        public ActionResult DashBoard()
        {
            return View();
        }
    }
}