using Lesson4.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.Domain.Abstraction
{
    public interface ICustomerRepository:IRepository<Customer>
    {
        //custom function for only customer
    }
}
