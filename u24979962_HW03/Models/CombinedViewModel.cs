using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u24979962_HW03.Models
{
    public class CombinedViewModel
    {
        public List<staffs> Staffs { get; set; }
        public List<customers> Customers { get; set; }
        public IEnumerable<products> Products { get; set; }
        public IEnumerable<categories> Categories { get; set; }
        public IEnumerable<brands> Brands { get; set; }
        public IEnumerable<orders> Orders { get; set; }
        public IEnumerable<order_items> Order_Items { get; set; }
        public IEnumerable<stores> Stores { get; set; }
        public int CurrentStaff { get; set; }
        public int CurrentCustomer { get; set; }
    }
}