using Project4Buisness;
using Project4DataAccess;
using Project4Entities;

namespace Project4ConsoleUI
{
    public class Program
    {
        static void Main(string[] args)
        {
            PizzaManager pizzaManager = new PizzaManager(new AdabellaPizzaDal());
            CustomerManager customerManager = new CustomerManager(new AdabellaCustomerDal());

            var result = from p in pizzaManager.GetAll()
                         join c in customerManager.GetAll()
                         on p.CustomerId equals c.CustomerId
                         where p.PizzaPrice > 190
                         orderby p.CustomerId
                         select new PizzaDto { CustomerId = c.CustomerId, CustomerFirstName = c.CustomerFirstName, PizzaName = p.PizzaName, PizzaPrice = p.PizzaPrice};


            foreach (var pizzaDto in result)
            {
                Console.WriteLine( "Sipariş No: {0}--- İsim: {1}---{2}---{3}TL",pizzaDto.CustomerId.ToString(), pizzaDto.CustomerFirstName, pizzaDto.PizzaName, pizzaDto.PizzaPrice);
            }

        }
    }
}
