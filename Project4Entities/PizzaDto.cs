using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4Entities
{
    public class PizzaDto:IEntitiy
    {
        public int CustomerId { get; set; }
        public string CustomerFirstName { get; set; }
        public string PizzaName { get; set; }
        
        public decimal PizzaPrice { get; set; }
    }
}
