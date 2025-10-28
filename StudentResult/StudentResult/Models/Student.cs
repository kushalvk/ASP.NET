using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentResult.Models
{
    public class Student
    {
        public string Name { get; set; }
        public int Semester { get; set; } = 1;
        public string Class { get; set; }
        public int Sub1 { get; set; } = 1;
        public int Sub2 { get; set; } = 1;
        public int Sub3 { get; set; } = 1;
        public int Total { get; set; }
        public double Percentage { get; set; }
    }
}