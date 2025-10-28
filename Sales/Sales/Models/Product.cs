using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sales.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
        public string Category { get; set; }
        public string PModel { get; set; }
        public string Brand { get; set; }
        public string Description { get; set; }
        public string IsAvailable { get; set; }
    }
}