using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCApplicationDemoNew1.Models;

namespace MVCApplicationDemoNew1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            // 1. ViewBag
            // 2. ViewData
            ViewBag.Name = "Niki";
            ViewData["Full Name"] = "Niki Bachani"; 
            return View();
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
        public ActionResult welcome()
        {
            ViewBag.Name = "Programmer - Niki";
            return View();
        }
        [HttpPost]
        public ActionResult welcome(string txtName)
        {
            ViewBag.Name = txtName;
            ViewBag.Output = "Student " + txtName;
            return View();
        }
        public ActionResult Registration()
        {
            ViewBag.SelectedHobbies = new List<string>();
            return View();
        }
        [HttpPost]
        public ActionResult Registration(string txtName,string rdoGender,
            string chkSports, string chkTravelling)
        {
            ViewBag.Name = txtName;
            string gender = string.Empty;   
            string hobbies = string.Empty;
            bool error = false;
            List<string> selcetdHobbies = new List<string>();
            if(txtName.Trim() == "")
            {
                error = true;
                ViewBag.NameError = "Name required";
            }
            else
            {
                ViewBag.NameError = String.Empty;
            }
            if (rdoGender == null)
            {
                ViewBag.GenderError = "Select the gender";
                ViewBag.SelectedGender = "";
                error = true;
            }
            else
            {
                ViewBag.SelectedGender = gender= rdoGender;
            }
            if(chkSports != null)
            {
                hobbies = chkSports;
                selcetdHobbies.Add(chkSports);
            }
            if(chkTravelling != null)
            {
                hobbies += hobbies.Equals(string.Empty) ? chkTravelling :  ", " + chkTravelling ;
                selcetdHobbies.Add(chkTravelling);
            }
            if(error == false)
            {
                ViewBag.Output = "Name: " + txtName+ "<br />";
                ViewBag.Output += "Gender: " + gender + "<br />";
                ViewBag.Output += hobbies.Equals(string.Empty) ? "" :
                                "Hobbies: " + hobbies;
                ViewBag.SelectedHobbies = selcetdHobbies;
            }
            return View();
        }

        public ActionResult UserRegistration()
        {
            // DropDownList of the ASP.NET? 
            // ListItem
            ViewBag.Countries = new List<SelectListItem>
            {
                new SelectListItem { Text="India",Value="India" },
                new SelectListItem { Text="China",Value="China" },
                new SelectListItem { Text="South Africa",Value="South Africa" },
            };
            ViewBag.Success = false;
            return View( new RegistrationUser());
        }
        [HttpPost]
        public ActionResult UserRegistration(RegistrationUser model)
        {
            ViewBag.Countries = new List<SelectListItem>
            {
                new SelectListItem { Text = "India", Value = "India" },
                new SelectListItem { Text = "USA", Value = "USA" },
                new SelectListItem { Text = "UK", Value = "UK" }
            };
            //if (string.IsNullOrWhiteSpace(model.Name))
            //{
            //    ViewBag.Success = false;
            //}
            //else
            //{
            //    ViewBag.Success = true;
            //}
            ViewBag.Success = !string.IsNullOrWhiteSpace(model.Name);
            return View(model);
        }

    }
}