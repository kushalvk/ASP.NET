using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UniversityDatabase.Models
{
    public class Student
    {
        public int SrudentID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Sem { get; set; } = 1;
        public string Class { get; set; }
        public int Sub1 { get; set; } = 1;
        public int Sub2 { get; set; } = 1;
        public int Sub3 { get; set; } = 1;
        public int Total { get; set; }
        public float Percentage { get; set; }
    }
}