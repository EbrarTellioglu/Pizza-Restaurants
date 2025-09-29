using Project4Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4Buisness
{
    public interface ICustomerService
    {
        List<Customer> GetAll();
        void Add(Customer customer);
    }
}
