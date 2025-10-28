using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentResult.Models;

namespace StudentResult.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Index()
        {
            ViewBag.Classes = new SelectList(new[] { "DIV-I", "DIV-II", "DIV-III" });
            return View("Details");
        }

        public ActionResult Details(Student s)
        {
            ViewBag.Classes = new SelectList(new[] { "DIV-I", "DIV-II", "DIV-III" });
            if (ModelState.IsValid)
            {
                s.Total = s.Sub1 + s.Sub2 + s.Sub3;
                s.Percentage = (s.Total / 3.0);
                ViewBag.Result = s;
            }

            return View(s);
        }
    }
}