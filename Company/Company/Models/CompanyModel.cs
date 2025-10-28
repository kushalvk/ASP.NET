using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Company.Models
{
    public class CompanyModel
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Experience { get; set; } = 0;
        public string Designation { get; set; }
        public int Salary { get; set; }
        public float Bonus { get; set; }
        public float NetSalary { get; set; }
    }
}