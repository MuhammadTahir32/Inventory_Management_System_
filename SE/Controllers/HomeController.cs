using SE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SE.Controllers
{
    public class HomeController : Controller
    {
        Model1 db = new Model1();
        public ActionResult indexadmin()
        {
            return View();
        }
        public ActionResult indexuser()
        {
            return View();
        }
        public ActionResult login()
        {
            return View();
        }
        [HttpPost]
            public ActionResult login(Admin obj)
        {
            int r = db.Admins.Where(x => x.Admin_Email == obj.Admin_Email && x.Admin_Password == obj.Admin_Password).Count();
            if(r==1)
            {
                return RedirectToAction("Indexadmin", "Home");
            }
            else
            {
                ViewBag.Message = "Invalid Credentials";
                return View();
            }
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}