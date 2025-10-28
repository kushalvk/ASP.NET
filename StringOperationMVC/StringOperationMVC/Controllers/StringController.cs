using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StringOperationMVC.Controllers
{
    public class StringController : Controller
    {
        // GET: String
        public ActionResult Index()
        {
            return View("About");
        }

        [HttpPost]
        public ActionResult About(int number, string rdo)
        {
            string ans = string.Empty;

            switch (rdo)
            {
                case "OddEven": ans = number % 2 == 0 ? "Even" : "Odd"; break;
                case "PositiveNagative": ans = number >= 0 ? "Positive" : "Nagative"; break;
                case "Square": ans = (number * number).ToString(); break;
                case "factorial":
                    int fact = 1;
                    for (int i = 1; i <= number; i++)
                    {
                        fact *= i;
                    }
                    ans = fact.ToString();
                    break;
            }

            ViewBag.Result = ans;

            return View();
        }
    }
}