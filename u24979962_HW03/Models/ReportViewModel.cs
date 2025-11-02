using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u24979962_HW03.Models
{
    public class ReportViewModel
    {
        public class ProductSalesData
        {
            public string ProductName { get; set; }
            public int TotalSold { get; set; }
            public decimal TotalRevenue { get; set; }
            public string BrandName { get; set; }
            public string CategoryName { get; set; }
        }

        public class StaffPerformanceData
        {
            public string StaffName { get; set; }
            public int TotalSales { get; set; }
            public decimal TotalRevenue { get; set; }
        }

        public class CustomerPerformanceData
        {
            public string CustomerName { get; set; }
            public int TotalOrders { get; set; }
            public decimal TotalSpent { get; set; }
        }

        public class MonthlySalesData
        {
            public string Month { get; set; }
            public int TotalSales { get; set; }
            public  decimal Revenue { get; set; }
        }

        public List<ProductSalesData> PopularProducts { get; set; } = new List<ProductSalesData>();
        public List<StaffPerformanceData> StaffPerformance { get; set; } = new List<StaffPerformanceData>();
        public List<CustomerPerformanceData> CustomerPerformance { get; set; } = new List<CustomerPerformanceData>();
        public List<MonthlySalesData> MonthlySales { get; set; } = new List<MonthlySalesData>();
        public List<SavedReport> SavedReports { get; set; } = new List<SavedReport>();
    }
    public class SavedReport
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime DateCreated { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
    }
}