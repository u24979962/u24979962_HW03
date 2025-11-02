using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using u24979962_HW03.Models;
using System;
using System.Collections.Generic;
using System.Web;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Web.Helpers;

namespace u24979962_HW03.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresContext db = new BikeStoresContext();
        public async Task<ActionResult> CombinedIndex(int staffPage = 1, int customerPage = 1)
        {
            var viewModel = new CombinedViewModel()
            {
                Orders = await db.orders.Include(o => o.staffs).Include(o => o.customers).Include(o => o.order_items.Select(oi => oi.products)).ToListAsync(),
                Staffs = await db.staffs.Include(s => s.stores).Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products))).ToListAsync(),
                Products = await db.products.Include(c => c.categories).Include(b => b.brands).ToListAsync(),
                Customers = await db.customers.Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products))).ToListAsync(),
                Stores = await db.stores.ToListAsync(),
                Categories = await db.categories.ToListAsync(),
                Brands = await db.brands.ToListAsync(),
                CurrentStaff = staffPage, 
                CurrentCustomer = customerPage
            };
            return View(viewModel);
        }

        public async Task<ActionResult> MaintainIndex()
        {
            var viewModel = new CombinedViewModel()
            {
                Orders = await db.orders.Include(o => o.staffs).Include(o => o.customers).Include(o => o.order_items.Select(oi => oi.products)).ToListAsync(),
                Staffs = await db.staffs.Include(s => s.stores).Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products))).ToListAsync(),
                Products = await db.products.Include(c => c.categories).Include(b => b.brands).ToListAsync(),
                Customers = await db.customers.Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products))).ToListAsync(),
                Stores = await db.stores.ToListAsync(),
                Categories = await db.categories.ToListAsync(),
                Brands = await db.brands.ToListAsync()
            };
            return View(viewModel);
        }

        //Get: Orders 
        public async Task<ActionResult> OrdersIndex()
        {
            var orders = db.orders.Include(s => s.staffs).Include(c => c.customers);
            return View(await orders.ToListAsync());
        }
        //Get: Order Details 
        public async Task<ActionResult> OrdersDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            orders order = await db.orders.FindAsync(id);
            if (order == null) 
            {
                return HttpNotFound();
            }
            return View(order);
        }

        //Get: Orders Create
        public ActionResult OrdersCreate()
        {
            ViewBag.staff_id = new SelectList(db.staffs, "staff_id", "first_name");
            ViewBag.customer_id = new SelectList(db.customers, "customer_id", "first_name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> OrdersCreate([Bind(Include = "staff_id, first_name, staff_id, customer_id, first_name,customer_id")] orders orders)
        {
            if (ModelState.IsValid)
            {
                db.orders.Add(orders);
            await db.SaveChangesAsync();
            return RedirectToAction("OrdersIndex");
            }
            ViewBag.staff_id = new SelectList(db.staffs, "staff_id", "first_name", orders.staff_id);
            ViewBag.customer_id = new SelectList(db.customers, "customer_id", "first_name", orders.customer_id);

            return View(orders);
        }

        //Get: Order_Items 
        public async Task<ActionResult> OrderItemIndex()
        {
            var orderitem = db.order_items.Include(p => p.product_id).Include(o => o.orders);
            return View(await orderitem.ToListAsync());
        }

        //Get: Order_Item details
        public async Task<ActionResult> OrderItemDetails(int? id)
        {
            if(id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            order_items order_Items = await db.order_items.FindAsync(id);
            if(order_Items == null)
            {
                return HttpNotFound();
            }
            return View(order_Items);
        }

        //Get: Staffs
        public async Task<ActionResult> StaffIndex()
        {
            var staffs = await db.staffs.Include(s => s.stores).Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products))).ToListAsync();
            return View(staffs);
        }

        //Get: Staff Details 
        public async Task<ActionResult> StaffDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var staffs = await db.staffs.Include(s => s.stores).Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products))).FirstOrDefaultAsync(s => s.staff_id == id);
            if (staffs == null) 
            {
                return HttpNotFound();
            }
            return View(staffs);
        }

        //Get: Staff Create
        public ActionResult StaffCreate()
        {
            return View();
        }

        //Post: Staff Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> StaffCreate([Bind(Include = "staff_id, first_name, last_name, email, phone, active, store_id, manager_id")] staffs staffs)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(staffs);
                await db.SaveChangesAsync();
                return RedirectToAction("CombinedIndex");
            }
            return View(staffs);
        }

        //Get: Staff Edit
        public async Task<ActionResult> StaffEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            staffs staffs = await db.staffs.FindAsync(id);
            if (staffs == null)
            {
                return HttpNotFound();
            }
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", staffs.store_id);
            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name", staffs.staff_id);
            return View(staffs);
        }

        //Post: Staff Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> StaffEdit([Bind(Include = "staff_id, first_name, last_name, email, phone, active, store_id, manager_id")] staffs staffs)
        {
            if (ModelState.IsValid)
            {
                db.Entry(staffs).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("MaintainIndex");
            }
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", staffs.store_id);
            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name", staffs.staff_id);
            return View(staffs);
        }

        //Get: Staff Delete 
        public async Task<ActionResult> StaffDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            staffs staffs = await db.staffs.FindAsync(id);
            if (staffs == null)
            {
                return HttpNotFound();
            }
            return View(staffs);
        }

        //Post: Staff Delete
        [HttpPost, ActionName("StaffDelete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> StaffDeleteConfirmed(int id)
        {
            staffs staffs = await db.staffs.FindAsync(id);
            db.staffs.Remove(staffs);
            await db.SaveChangesAsync();
            return RedirectToAction("MaintainIndex");
        }

        //Customer
        public async Task<ActionResult> CustomerIndex()
        {
            var customers = await db.customers.Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products))).ToListAsync();
            return View(customers);
        }

        //Get: Customer Details 
        public async Task<ActionResult> CustomerDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var customers = await db.customers.Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products))).FirstOrDefaultAsync(c => c.customer_id == id);
            if (customers == null)
            {
                return HttpNotFound();
            }
            return View(customers);
        }

        //Get: Customer Create
        public ActionResult CustomerCreate()
        {
            return View();
        }

        //Post: Customer Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CustomerCreate([Bind(Include = "customer_id, first_name, last_name, phone, email, street, city, state, zip_code")] customers customers)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(customers);
                await db.SaveChangesAsync();
                return RedirectToAction("CombinedIndex");
            }
            return View(customers);
        }

        //Get: Customer Edit
        public async Task<ActionResult> CustomerEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            customers customers = await db.customers.FindAsync(id);
            if (customers == null)
            {
                return HttpNotFound();
            }
            return View(customers);
        }

        //Post: Customer Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CustomerEdit([Bind(Include = "customer_id, first_name, last_name, phone, email, street, city, state, zip_code")] customers customers)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customers).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("MaintainIndex");
            }
            return View(customers);
        }

        //Get: Customer Delete 
        public async Task<ActionResult> CustomerDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            customers customers = await db.customers.FindAsync(id);
            if (customers == null)
            {
                return HttpNotFound();
            }
            return View(customers);
        }

        //Post: Customer Delete
        [HttpPost, ActionName("CustomerDelete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CustomerDeleteConfirmed(int id)
        {
            customers customers = await db.customers.FindAsync(id);
            db.customers.Remove(customers);
            await db.SaveChangesAsync();
            return RedirectToAction("MaintainIndex");
        }

        //Products
        public async Task<ActionResult> ProductIndex()
        {
            return View(await db.products.Include(c => c.categories).Include(b => b.brands).ToListAsync());
        }

        //Get: Product Details 
        public async Task<ActionResult> ProductDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = await db.products.FindAsync(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            return View(products);
        }

        //Get: Product Create
        public ActionResult ProductCreate()
        {
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name");
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name");
            return View();
        }

        //Post: Product Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ProductCreate([Bind(Include = "product_id, product_name, category_id, brand_id, model_year, price_list")] products products)
        {
            if (ModelState.IsValid)
            {
                db.products.Add(products);
                await db.SaveChangesAsync();
                return RedirectToAction("ProductIndex");
            }
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            return View(products);
        }

        //Get: Product Edit
        public async Task<ActionResult> ProductEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = await db.products.FindAsync(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            return View(products);
        }

        //Post: Product Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ProductEdit([Bind(Include = "product_id, product_name, category_id, brand_id, model_year, list_price")] products products)
        {
            if (ModelState.IsValid)
            {
                db.Entry(products).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("MaintainIndex");
            }
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            return View(products);
        }

        //Get: Product Delete 
        public async Task<ActionResult> ProductDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = await db.products.FindAsync(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            return View(products);
        }

        //Post: Product Delete
        [HttpPost, ActionName("ProductDelete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ProductDeleteConfirmed(int id)
        {
            products products = await db.products.FindAsync(id);
            db.products.Remove(products);
            await db.SaveChangesAsync();
            return RedirectToAction("MaintainIndex");
        }

        //Get: Store
        public async Task<ActionResult> StoreIndex()
        {
            return View(await db.stores.ToListAsync());
        }

        //Get: Store Details 
        public async Task<ActionResult> StoreDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            stores stores = await db.stores.FindAsync(id);
            if (stores == null)
            {
                return HttpNotFound();
            }
            return View(stores);
        }

        //Get: Store Create
        public ActionResult StoreCreate()
        {
            return View();
        }

        //Post: Store Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> StoreCreate([Bind(Include = "store_id, store_name")] stores stores)
        {
            if (ModelState.IsValid)
            {
                db.stores.Add(stores);
                await db.SaveChangesAsync();
                return RedirectToAction("StoreIndex");
            }
            return View(stores);
        }

        //Get: Category
        public async Task<ActionResult> CategoryIndex()
        {
            return View(await db.categories.ToListAsync());
        }

        //Get: Category Details 
        public async Task<ActionResult> CategoryDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            categories categories = await db.categories.FindAsync(id);
            if (categories == null)
            {
                return HttpNotFound();
            }
            return View(categories);
        }

        //Get: Category Create
        public ActionResult CategoryCreate()
        {
            return View();
        }

        //Post: Category Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CategoryCreate([Bind(Include = "category_id, category_name")] categories categories)
        {
            if (ModelState.IsValid)
            {
                db.categories.Add(categories);
                await db.SaveChangesAsync();
                return RedirectToAction("CategoryIndex");
            }
            return View(categories);
        }

        //Get: Brand
        public async Task<ActionResult> BrandIndex()
        {
            return View(await db.brands.ToListAsync());
        }

        //Get: Brand Details 
        public async Task<ActionResult> BrandDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            brands brands = await db.brands.FindAsync(id);
            if (brands == null)
            {
                return HttpNotFound();
            }
            return View(brands);
        }

        //Get: Brand Create
        public ActionResult BrandCreate()
        {
            return View();
        }

        //Post: Brand Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> BrandCreate([Bind(Include = "brand_id, brand_name")] brands brands)
        {
            if (ModelState.IsValid)
            {
                db.brands.Add(brands);
                await db.SaveChangesAsync();
                return RedirectToAction("BrandIndex");
            }
            return View(brands);
        }

        //REPORTS
        public async Task<ActionResult> ReportIndex()
        {
            var viewModel = new ReportViewModel();
            viewModel.PopularProducts = await db.order_items.Include(oi => oi.products.brands).Include(oi => oi.products.categories).Where(oi => oi.products != null).GroupBy(oi => new { oi.products.product_name, BrandName = oi.products.brands.brand_name ?? "Unknown", CategoryName = oi.products.categories.category_name ?? "Unknown"}).Select(g => new ReportViewModel.ProductSalesData { ProductName = g.Key.product_name ?? "Unknown", BrandName = g.Key.BrandName, CategoryName = g.Key.CategoryName, TotalSold = g.Sum(x => x.quantity), TotalRevenue = g.Sum(x => x.quantity * x.list_price * (1 - x.discount)) }).OrderByDescending(p => p.TotalSold).Take(10).ToListAsync();

            viewModel.StaffPerformance = await db.orders.Include(o => o.staffs).Include(o => o.order_items).Where(o => o.staffs != null).GroupBy(o => new { o.staff_id, StaffName = (o.staffs.first_name + " " + o.staffs.last_name) ?? "Unknown Staff Member" }).Select(g => new ReportViewModel.StaffPerformanceData { StaffName = g.Key.StaffName, TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), TotalRevenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderByDescending(s => s.TotalRevenue).ToListAsync();

            viewModel.CustomerPerformance = await db.orders.Include(o => o.customers).Include(o => o.order_items).GroupBy(o => new { o.customer_id, CustomerName = (o.customers.first_name + " " + o.customers.last_name) ?? "Unknown Customer" }).Select(g => new ReportViewModel.CustomerPerformanceData { CustomerName = g.Key.CustomerName, TotalOrders = g.Count(), TotalSpent = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderByDescending(c => c.TotalSpent).Take(10).ToListAsync();

            //viewModel.MonthlySales = await db.orders.Include(o => o.order_items).GroupBy(o => new { Year = o.order_date.Year, Month = o.order_date.Month }).Select(g => new ReportViewModel.MonthlySalesData { Month = g.Key.Year + "-" + g.Key.Month.ToString("00"), TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), Revenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount))}).OrderBy(m => m.Month).ToListAsync();
            var monthlySalesData = await db.orders.Include(o => o.order_items).Where(o => o.order_date != null).GroupBy(o => new { Year = o.order_date.Year, Month = o.order_date.Month }).Select(g => new { g.Key.Year, g.Key.Month, TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), Revenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderBy(m => m.Year).ThenBy(m => m.Month).ToListAsync();
            viewModel.MonthlySales = monthlySalesData.Select(m => new ReportViewModel.MonthlySalesData
            {
                Month = $"{m.Year}-{m.Month:00}",
                TotalSales = m.TotalSales,
                Revenue = m.Revenue
            }).ToList();

            viewModel.SavedReports = GetSavedReports();
            return View(viewModel);
        }

        private List<SavedReport> GetSavedReports()
        {
            var reports = new List<SavedReport>();
            var archivePath = Server.MapPath("~/Reports");
            if (Directory.Exists(archivePath))
            {
                var files = Directory.GetFiles(archivePath);
                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    reports.Add(new SavedReport
                    {
                        FileName = fileInfo.Name,
                        FilePath = file, 
                        DateCreated = fileInfo.CreationTime, 
                        FileSize = fileInfo.Length,
                        FileType = fileInfo.Extension
                    });
                }
            }
            return reports.OrderByDescending(r => r.DateCreated).ToList();
        }

        [HttpPost]
        public ActionResult ExportToExcel(string fileName)
        {
            try 
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws1 = workbook.Worksheets.Add("Popular Products");
                    var popularProducts = db.order_items.Include(oi => oi.products.brands).Include(oi => oi.products.categories).Where(oi => oi.products != null).GroupBy(oi => new { oi.products.product_name, BrandName = oi.products.brands.brand_name ?? "Unknown", CategoryName = oi.products.categories.category_name ?? "Unknown" }).Select(g => new ReportViewModel.ProductSalesData { ProductName = g.Key.product_name ?? "Unknown", BrandName = g.Key.BrandName, CategoryName = g.Key.CategoryName, TotalSold = g.Sum(x => x.quantity), TotalRevenue = g.Sum(x => x.quantity * x.list_price * (1 - x.discount)) }).OrderByDescending(p => p.TotalSold).Take(10).ToList();
                    ws1.Cell(1, 1).Value = "Product Name";
                    ws1.Cell(1, 2).Value = "Brand";
                    ws1.Cell(1, 3).Value = "Category";
                    ws1.Cell(1, 4).Value = "Total Sold";
                    ws1.Cell(1, 5).Value = "Total Revenue";
                    int row = 2;
                    foreach(var product in popularProducts)
                    {
                        ws1.Cell(row, 1).Value = product.ProductName;
                        ws1.Cell(row, 2).Value = product.BrandName;
                        ws1.Cell(row, 3).Value = product.CategoryName;
                        ws1.Cell(row, 4).Value = product.TotalSold;
                        ws1.Cell(row, 5).Value = product.TotalRevenue;
                        row++;
                    }
                    ws1.Columns().AdjustToContents();

                    var ws2 = workbook.Worksheets.Add("Staff Performance");
                    var staffPerformance = db.orders.Include(o => o.staffs).Include(o => o.order_items).Where(o => o.staffs != null).GroupBy(o => new { o.staff_id, StaffName = o.staffs.first_name + " " + o.staffs.last_name }).Select(g => new { StaffName = g.Key.StaffName, TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), TotalRevenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderByDescending(s => s.TotalRevenue).ToList();

                    ws2.Cell(1, 1).Value = "Staff Name";
                    ws2.Cell(1, 2).Value = "Total Sales";
                    ws2.Cell(1, 3).Value = "Total Revenue";

                    row = 2; 
                    foreach (var staff in staffPerformance)
                    {
                        ws2.Cell(row, 1).Value = staff.StaffName;
                        ws2.Cell(row, 2).Value = staff.TotalSales;
                        ws2.Cell(row, 3).Value = staff.TotalRevenue;
                        row++;
                    }
                    ws2.Columns().AdjustToContents();

                    var ws3 = workbook.Worksheets.Add("Customer Performance");
                    var customerPerformance = db.orders.Include(o => o.customers).Include(o => o.order_items).Where(o => o.customers != null).GroupBy(o => new { o.customer_id, CustomerName = o.customers.first_name + " " + o.customers.last_name }).Select(g => new { CustomerName = g.Key.CustomerName, TotalOrders = g.Count(), TotalSpent = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderByDescending(c => c.TotalSpent).Take(10).ToList();
                    ws3.Cell(1, 1).Value = "Customer Name";
                    ws3.Cell(1, 2).Value = "Total Orders";
                    ws3.Cell(1, 3).Value = "Total Spent";
                    row = 2; 
                    foreach (var customer in customerPerformance)
                    {
                        ws3.Cell(row, 1).Value = customer.CustomerName;
                        ws3.Cell(row, 2).Value = customer.TotalOrders;
                        ws3.Cell(row, 3).Value = customer.TotalSpent;
                        row++;
                    }
                    ws3.Columns().AdjustToContents();

                    var ws4 = workbook.Worksheets.Add("Monthly Sales");
                    //var monthlySales = db.orders.Include(o => o.order_items).GroupBy(o => new { Year = o.order_date.Year, Month = o.order_date.Month }).Select(g => new { Month = g.Key.Year + "-" + g.Key.Month.ToString("00"), TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), Revenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderBy(m => m.Month).ToList();
                    
                    var monthlySalesData = db.orders.Include(o => o.order_items).Where(o => o.order_date != null).GroupBy(o => new { Year = o.order_date.Year, Month = o.order_date.Month }).Select(g => new { g.Key.Year, g.Key.Month, TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), Revenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderBy(m => m.Year).ThenBy(m => m.Month).ToList();
                    var monthlySales = monthlySalesData.Select(m => new{ Month = m.Year + "-" + m.Month.ToString("00"), TotalSales = m.TotalSales, Revenue = m.Revenue}).ToList();
                    ws4.Cell(1, 1).Value = "Month";
                    ws4.Cell(1, 2).Value = "Total Sales";
                    ws4.Cell(1, 3).Value = "Revenue";
                    row = 2;
                    foreach(var sale in monthlySales)
                    {
                        ws4.Cell(row, 1).Value = sale.Month;
                        ws4.Cell(row, 2).Value = sale.TotalSales;
                        ws4.Cell(row, 3).Value = sale.Revenue;
                        row++;
                    }
                    ws4.Columns().AdjustToContents();

                    var archivePath = Server.MapPath("~/Reports");
                    if (!Directory.Exists(archivePath))
                    {
                        Directory.CreateDirectory(archivePath);
                    }
                    var filePath = Path.Combine(archivePath, fileName + ".xlsx");
                    workbook.SaveAs(filePath);
                    TempData["SuccessMessage"] = "Report exported to Excel successfully!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting report: " + ex.Message;
            }
            return RedirectToAction("ReportIndex");
        }

        [HttpPost]
        public ActionResult ExportToPDF(string fileName)
        {
            try
            {
                var archivePath = Server.MapPath("~/Reports");
                if (!Directory.Exists(archivePath))
                {
                    Directory.CreateDirectory(archivePath);
                }

                var filePath = Path.Combine(archivePath, fileName + ".pdf");
                using(FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4, 25, 25, 30, 30);
                    PdfWriter writer = PdfWriter.GetInstance(document, fs);
                    document.Open();

                    Font titleFont = FontFactory.GetFont("Arial", 16, Font.BOLD);
                    Paragraph title = new Paragraph("Bikes Sales Report\n\n", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    document.Add(title);

                    Font headerFont = FontFactory.GetFont("Arial", 14, Font.BOLD);
                    Paragraph header1 = new Paragraph("Popular Products\n\n", headerFont);
                    document.Add(header1);
                    PdfPTable table1 = new PdfPTable(5);
                    table1.WidthPercentage = 100;
                    table1.AddCell("Product Name");
                    table1.AddCell("Brand");
                    table1.AddCell("Category");
                    table1.AddCell("Total Sold");
                    table1.AddCell("Revenue");
                    var popularProducts = db.order_items.Include(oi => oi.products.brands).Include(oi => oi.products.categories).Where(oi => oi.products != null).GroupBy(oi => new { oi.products.product_name, BrandName = oi.products.brands.brand_name ?? "Unknown", CategoryName = oi.products.categories.category_name ?? "Unknown" }).Select(g => new ReportViewModel.ProductSalesData { ProductName = g.Key.product_name ?? "Unknown", BrandName = g.Key.BrandName, CategoryName = g.Key.CategoryName, TotalSold = g.Sum(x => x.quantity), TotalRevenue = g.Sum(x => x.quantity * x.list_price * (1 - x.discount)) }).OrderByDescending(p => p.TotalSold).Take(10).ToList();
                    foreach(var product in popularProducts)
                    {
                        table1.AddCell(product.ProductName);
                        table1.AddCell(product.BrandName);
                        table1.AddCell(product.CategoryName);
                        table1.AddCell(product.TotalSold.ToString());
                        table1.AddCell(product.TotalRevenue.ToString("C"));
                    }
                    document.Add(table1);
                    document.Add(new Paragraph("\n"));

                    Paragraph header2 = new Paragraph("Staff Performance\n\n", headerFont);
                    document.Add(header2);
                    PdfPTable table2 = new PdfPTable(3);
                    table2.WidthPercentage = 100;
                    table2.AddCell("Staff Name");
                    table2.AddCell("Total Sales");
                    table2.AddCell("Total Revenue");

                    var staffPerformance = db.orders.Include(o => o.staffs).Include(o => o.order_items).Where(o => o.staffs != null).GroupBy(o => new { o.staff_id, StaffName = (o.staffs.first_name + " " + o.staffs.last_name) ?? "Unknown Staff Member" }).Select(g => new { StaffName = g.Key.StaffName, TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), TotalRevenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderByDescending(s => s.TotalRevenue).ToList();
                    foreach(var staff in staffPerformance)
                    {
                        table2.AddCell(staff.StaffName);
                        table2.AddCell(staff.TotalSales.ToString());
                        table2.AddCell(staff.TotalRevenue.ToString("C"));
                    }
                    document.Add(table2);
                    document.Add(new Paragraph("\n"));

                    Paragraph header3 = new Paragraph("Customer Performance\n\n", headerFont);
                    document.Add(header3);
                    PdfPTable table3 = new PdfPTable(3);
                    table3.WidthPercentage = 100;
                    table3.AddCell("Customer Name");
                    table3.AddCell("Total Orders");
                    table3.AddCell("Total Spent");

                    var customerPerformance = db.orders.Include(o => o.customers).Include(o => o.order_items).Where(o => o.customers != null).GroupBy(o => new { o.customer_id, CustomerName = (o.customers.first_name + " " + o.customers.last_name) ?? "Unknown Customer" }).Select(g => new { CustomerName = g.Key.CustomerName, TotalOrders = g.Count(), TotalSpent = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderByDescending(c => c.TotalSpent).Take(10).ToList();
                    foreach(var customer in customerPerformance)
                    {
                        table3.AddCell(customer.CustomerName);
                        table3.AddCell(customer.TotalOrders.ToString());
                        table3.AddCell(customer.TotalSpent.ToString("C"));
                    }
                    document.Add(table3);
                    document.Add(new Paragraph("\n"));

                    Paragraph header4 = new Paragraph("Monthly Sales\n\n", headerFont);
                    document.Add(header4);
                    PdfPTable table4 = new PdfPTable(3);
                    table4.WidthPercentage = 100;
                    table4.AddCell("Month");
                    table4.AddCell("Total Sales");
                    table4.AddCell("Revenue");

                    //var monthlySales = db.orders.Include(o => o.order_items).GroupBy(o => new { Year = o.order_date.Year, Month = o.order_date.Month }).Select(g => new { Month = g.Key.Year + "-" + g.Key.Month.ToString("00"), TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), Revenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderBy(m => m.Month).ToList();
                    var monthlySalesData = db.orders.Include(o => o.order_items).Where(o => o.order_date != null).GroupBy(o => new { Year = o.order_date.Year, Month = o.order_date.Month }).Select(g => new { g.Key.Year, g.Key.Month, TotalSales = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity), Revenue = g.SelectMany(o => o.order_items).Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)) }).OrderBy(m => m.Year).ThenBy(m => m.Month).ToList();
                    var monthlySales = monthlySalesData.Select(m => new { Month = m.Year + "-" + m.Month.ToString("00"), TotalSales = m.TotalSales, Revenue = m.Revenue }).ToList();
                    foreach (var sales in monthlySales)
                    {
                        table4.AddCell(sales.Month);
                        table4.AddCell(sales.TotalSales.ToString());
                        table4.AddCell(sales.Revenue.ToString("C"));
                    }
                    document.Add(table4);
                    document.Close();
                }
                TempData["SuccessMessage"] = "Report exported to PDF successfully!";
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting report: " + ex.Message;
            }
            return RedirectToAction("ReportIndex");
        }

        public ActionResult DownloadReport(string fileName)
        {
            var filePath = Server.MapPath("~/Reports/" + fileName);
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            TempData["ErrorMessage"] = "File not found.";
            return RedirectToAction("ReportIndex");
        }

        [HttpPost]
        public ActionResult DeleteReport(string fileName)
        {
            try
            {
                var filePath = Server.MapPath("~/Reports/" + fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    TempData["SuccessMessage"] = "Report deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting report: " + ex.Message;
            }
            return RedirectToAction("ReportIndex");
        }
    }
}