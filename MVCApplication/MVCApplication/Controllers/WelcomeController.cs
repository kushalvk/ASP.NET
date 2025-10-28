using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCApplication.Controllers
{
    public class WelcomeController : Controller
    {
        // GET: Welcome
        public ActionResult Index()
        {
            ViewBag.Username = "Guest User";
            return View("Welcome");
        }

        [HttpPost]
        public ActionResult UpdateUsername(string username)
        {
            ViewBag.NewUsername = "Welcome New User " + username;

            return View("Welcome");
        }

        [HttpPost]
        public ActionResult StudentForm(string name, string email, string gender, string stdid, string div)
        {
            ViewBag.name = "Name: " + name;
            ViewBag.email = "Email: " + email;
            ViewBag.gender = "Gender: " + gender;
            ViewBag.stdid = "Student ID: " + stdid;
            ViewBag.div = "Div: " + div;

            return View("Welcome");
        }
    }
}