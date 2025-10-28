using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCApplicationDemoNew1.Models
{
    public class RegistrationUser // Name of the model
    {
        //(Strongly Type of Html helper method)
        // Textboxes 
        public string Name { get; set; }
        public string Email { get; set; }

        public int Age { get; set; } = 1;

        // RadioButton
        public string Gender { get; set; }

        // Checkbox
        public bool AcceptTerms { get; set; }

        // Dropdown
        public string Country { get; set; }
    }
}