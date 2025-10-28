using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EmployeeSalaryMVC.Models
{
    public class Employee
    {
        public string Name { get; set; }
        public int Experience { get; set; }
        public string Designation { get; set; }
        public string Gender { get; set; }
        public double Salary { get; set; }
        public double Bonus { get; set; }
        public double NetSalary { get; set; }
    }
}