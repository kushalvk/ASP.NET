using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ArithmeticMVC.Controllers
{
    public class ArithmeticController : Controller
    {
        // GET: Arithmetic
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(int no1, int no2, string btn)
        {
            int ans = 0;

            switch(btn)
            {
                case "+": ans = no1 + no2; break;
                case "-": ans = no1 - no2; break;
                case "*": ans = no1 * no2; break;
                case "/": ans = no2 != 0 ? no1 / no2 : 0; break;
            }

            ViewBag.Result = ans;

            return View();
        }
    }
}