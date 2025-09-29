using Project4DataAccess;
using Project4Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4Buisness
{
    public class PizzaManager:IPizzaService
    {
        IPizzaDal _pizzaDal;
        public PizzaManager(IPizzaDal pizzaDal)
        {
            _pizzaDal = pizzaDal;
        }

        public void Add(Pizza pizza)
        {
            _pizzaDal.Add(pizza);
        }

        public List<Pizza> GetAll()
        {
            return _pizzaDal.GetAll();  
        }
    }
}
