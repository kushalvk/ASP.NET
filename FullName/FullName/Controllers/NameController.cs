using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FullName.Controllers
{
    public class NameController : Controller
    {
        // GET: Name
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult NameGenerator(string fName, string mName, string lName)
        {
            ViewBag.FullName = fName + " " + mName + " " + lName;
            return View("Index");
        }
    }
}