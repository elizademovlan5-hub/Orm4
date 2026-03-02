using Lesson4.Domain.Abstraction;
using Lesson4.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.DataAccess
{
    public class OrderRepository : IOrderRepository
    {
        private readonly FluentDbContext _context;

        public OrderRepository(FluentDbContext context)
        {
            _context = context;
        }

        public void AddData(Order data)
        {
            _context.Orders.Add(data);
        }

        public void DeleteData(Order data)
        {
            _context.Orders.Remove(data);
        }

        public IEnumerable<Order> GetAll()
        {
            return _context.Orders;
        }

        public Order GetData(int id)
        {
            return _context.Orders.SingleOrDefault(c => c.Id == id);
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }

        public void UpdateData(Order data)
        {
            _context.Orders.Update(data);
        }
    }
}
