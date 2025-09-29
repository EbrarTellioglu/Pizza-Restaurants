using Project4Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4DataAccess
{
    public class AdabellaCustomerDal:ICustomerDal
    {
        List<Customer> customers;
        public AdabellaCustomerDal()
        {
            customers = new List<Customer>
            {
                new Customer {CustomerId = 10, CustomerFirstName = "Tuğçe", CustomerLastName = "Taşkın" },
                new Customer {CustomerId = 20, CustomerFirstName = "Dilara", CustomerLastName = "Taşkın" },
                new Customer {CustomerId = 30, CustomerFirstName = "Hilal" , CustomerLastName = "Saracı"},
                new Customer {CustomerId = 40, CustomerFirstName = "Nur", CustomerLastName= "Demir" },
                new Customer {CustomerId = 50, CustomerFirstName = "Ebrar", CustomerLastName = "Çakıroğlu" },
            };

        }

        public void Add(Customer entity)
        {
            customers.Add(entity);
        }

        public List<Customer> GetAll()
        {
            return customers;
        }
    }
}
