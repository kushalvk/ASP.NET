using EmployeeSalaryMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeSalaryMVC.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            ViewBag.Designations = new SelectList(new[]
            {
                "Fresher", "Junior Developer", "Senior Developer", "Team Leader", "Project Manager"
            });
            return View("Create");
        }

        [HttpPost]
        public ActionResult Create(Employee e)
        {
            ViewBag.Designations = new SelectList(new[]
            {
                "Fresher", "Junior Developer", "Senior Developer", "Team Leader", "Project Manager"
            });

            if (ModelState.IsValid)
            {
                double bonusPercent = 0;

                if (e.Salary >= 10000 && e.Salary <= 50000)
                    bonusPercent = 10;
                else if (e.Salary > 50000 && e.Salary <= 80000)
                    bonusPercent = 5;
                else if (e.Salary > 80000)
                    bonusPercent = 2.5;

                e.Bonus = (e.Salary * bonusPercent) / 100;
                e.NetSalary = e.Salary + e.Bonus;

                ViewBag.Result = e;
            }

            return View(e);
        }
    }
}