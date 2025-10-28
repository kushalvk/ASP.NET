using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCApplicationDemoNew1.Models;
namespace MVCApplicationDemoNew1.Controllers
{
    public class MarksheetController : Controller
    {
        // GET: Marksheet
        public ActionResult Index()
        {
            // ListItem : Text, Value, Selected, Enable
            // SelectListItem: Text, Value, Selected, Disabled, Group
            List<SelectListItem> Division = new List<SelectListItem>()
           {
               new SelectListItem(){Text="Div-II",Value="2"},  
               new SelectListItem(){Text="Div-I",Value="1"},
               new SelectListItem(){Text="Div-III",Value="3"},
           };
            ViewBag.Division = Division;
            ViewBag.IsDisplay = false;
            Student student = new Student(){Class="1" };
            return View(student); // Binding the view with the student mod
        }
        [HttpPost]
        public ActionResult Index(Student student)
        {
            student.Total = student.Sub1 + student.Sub2+student.Sub3;
            student.Percentage = student.Total / 3.0f;
            ViewBag.IsDisplay = true;
            List<SelectListItem> Division = new List<SelectListItem>()
           {
               new SelectListItem(){Text="Div-II",Value="2"},
               new SelectListItem(){Text="Div-I",Value="1"},
               new SelectListItem(){Text="Div-III",Value="3"},
           };
            ViewBag.Division = Division;
            return View(student);
        }
    }
}