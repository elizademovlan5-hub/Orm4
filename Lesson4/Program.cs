using Lesson4.DataAccess;
using Lesson4.Domain.Entities;

namespace Lesson4
{
    public class Program
    {
        static FluentDbContext dbContext = new FluentDbContext();
        static EFUnitOfWork _context = new EFUnitOfWork(dbContext);
        static void Main(string[] args)
        {
            //IUnitOfWork

            //var c1 = new Customer
            //{
            //    City = "Baku",
            //    CompanyName = "Step IT",
            //    ContactName = "+994-211-11-11",
            //    SeriaNo = "AA123"
            //};


            //var c2 = new Customer
            //{
            //    City = "Baku",
            //    CompanyName = "Elvin MMC",
            //    ContactName = "+994-222-11-11",
            //    SeriaNo = "AA4321"
            //};

            //_context.CustomerRepository.AddData(c1);
            //_context.CustomerRepository.AddData(c2);

            //_context.CustomerRepository.SaveChanges();


            //var customers = _context.CustomerRepository.GetAll();

            //foreach (var c in customers)
            //{
            //    Console.WriteLine($"{c.City} {c.CompanyName} {c.ContactName}");
            //}


            var o1 = new Order
            {
                OrderDate = DateTime.Now,
                ImagePath = "Movlan",
                CustomerId = 1
            };


            var o2 = new Order
            {
                OrderDate = DateTime.Now.AddDays(-2),
                ImagePath= "Kenan",
                CustomerId = 2
            };

            _context.OrderRepository.AddData(o1);
            _context.OrderRepository.AddData(o2);

            _context.OrderRepository.SaveChanges();


            var customers = _context.OrderRepository.GetAll();

            foreach (var o in customers)
            {
                Console.WriteLine($"{o.OrderDate} {o.ImagePath} {o.CustomerId}");
            }





        }
    }
}
