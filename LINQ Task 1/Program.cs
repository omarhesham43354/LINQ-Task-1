using LINQ_Task_1.Data;
using LINQ_Task_1.Models;
using Microsoft.EntityFrameworkCore;

namespace LINQ_Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();
            // 1
            var customer = _context.Customers1.Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            });
                
            foreach(var item in customer)
            {
                Console.WriteLine($"{item.FirstName} , {item.LastName} , {item.Email}");
            }

            // 2
            var order = _context.Orders1.Where(o => o.StaffId == 3);

            // 3
            var pr = _context.Products1.Where(p => p.Category.CategoryName == "Mountain Bikes");

            // 4
            var orders = _context.Orders1.GroupBy(o => o.StoreId).Select(o => new
                {
                     o.Key,
                    Count = o.Count()
                });


            // 5

            var orders1 = _context.Orders1.Where(o => o.ShippedDate == null);

            // 6
            var Customer = _context.Customers1.Select(c => new
            {
                FullName = c.FirstName + " " + c.LastName,
     
            });

            // 7
            var prod = _context.Products1
            .Where(p => p.OrderItems.Any());

            // 8
            var Sto = _context.Stocks.Where(s => s.Quantity < 5).Select(s => new
            {
                s.Product.ProductName,
                s.StoreId,
                s.Quantity
            });

            // 9
            var Prote = _context.Products1.FirstOrDefault();

            // 10
            var p = _context.Products1.Where(p => p.ModelYear == 2018);

            // 11
            var p2 = _context.Products1.Select(p => new
            {
                p.ProductName,
                TimesOrdered = p.OrderItems.Count()
            });

            // 12
            var p3 = _context.Products.Count(p => p.CategoryId == 1);

            // 13
            var q13 = _context.Products1.Average(p => p.ListPrice);


            // 14
            var p4 = _context.Products1.Find(5);
            
             var p5 = _context.Products1.FirstOrDefault(p => p.ProductId == 5);


            // 16
            var Staff = _context.Staffs.Select(s => new
            {
                FullName = s.FirstName + " " + s.LastName,
                
            });

            // 17
            var st = _context.Staffs.Where(s => s.Active == 1).Select(s => new
            {
                s.FirstName,
                s.LastName,
                s.Phone
            });

            // 18
            var p6 = _context.Products1.Select(p => new
            {
                p.ProductName,
                p.Brand.BrandName,
                p.Category.CategoryName
            });

            // 19
            var p7 = _context.Orders1.Where(o => o.OrderStatus == 4);

            // 20
            var p8 = _context.Products1.Select(p => new
            {
                p.ProductName,
                Sum = p.OrderItems.Sum(o => o.Quantity)
            });
            
               









        }
    }
}
