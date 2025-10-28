using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCApplicationDemoNew1.Controllers
{
    public class MiscController : Controller
    {
        // GET: Misc
        public ActionResult Index()
        {
            ViewBag.Name = "Nikhil";
            return View();
        }
        [HttpPost]
        public ActionResult Index(string txtName)
        {
            if(String.IsNullOrEmpty(txtName))
            {
                ViewBag.NameError = "Name required";
                return View();
            }
            else
            {
                ViewBag.NameDisplay= txtName;
                ViewBag.NameError = "";
                ViewBag.Name = "Welcome "+ txtName.ToUpper();
                return View();
            }
        }
    }
}