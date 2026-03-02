using Lesson4.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.DataAccess
{
    public class EFUnitOfWork : IUnitOfWork
    {
        private readonly FluentDbContext _context;

        public EFUnitOfWork(FluentDbContext context)
        {
            _context = context;
        }

        public ICustomerRepository CustomerRepository => new CustomerRepository(_context);

        public IOrderRepository OrderRepository => new OrderRepository(_context);
    }
}
