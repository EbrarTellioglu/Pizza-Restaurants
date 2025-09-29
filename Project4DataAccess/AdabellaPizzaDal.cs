using Project4Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4DataAccess
{
    public class AdabellaPizzaDal : IPizzaDal
    {
        List<Pizza> pizzas;
        
        public AdabellaPizzaDal()
        {
            pizzas = new List<Pizza>
            {
                new Pizza {PizzaId = 1, CustomerId = 10, PizzaName= "Adabella", Ingredients = new List<Ingredients>
                {Ingredients.AdabellaSos, Ingredients.DomatesSos, Ingredients.Mozzarella, Ingredients.Pastırma, Ingredients.Kıyma, Ingredients.Soğan, Ingredients.Mantar },
                DoughThickness = "Thick", PizzaSize = "Large", PizzaPrice = 260
                },
                new Pizza {PizzaId = 2, CustomerId = 20, PizzaName= "Cheddar and Meat", Ingredients = new List<Ingredients>
                {Ingredients.AdabellaSos, Ingredients.DomatesSos, Ingredients.Mozzarella, Ingredients.Cheddar, Ingredients.Kıyma, Ingredients.Bonfile, Ingredients.Jalapeno },
                DoughThickness = "Thin", PizzaSize = "Medium", PizzaPrice = 260
                },
                new Pizza {PizzaId = 3, CustomerId = 30, PizzaName= "Spicy Chicken", Ingredients = new List<Ingredients>
                {Ingredients.AdabellaSos, Ingredients.DomatesSos, Ingredients.Mozzarella, Ingredients.Tavuk, Ingredients.Jalapeno},
                DoughThickness = "Regular", PizzaSize = "Medium", PizzaPrice = 240
                },
                new Pizza {PizzaId = 4, CustomerId = 40, PizzaName= "Spicy Pepperoni", Ingredients = new List<Ingredients>
                {Ingredients.DomatesSos, Ingredients.Mozzarella, Ingredients.Sucuk},
                DoughThickness = "Thick", PizzaSize = "Small", PizzaPrice = 230
                },
                new Pizza {PizzaId = 5, CustomerId = 50, PizzaName= "Margarita", Ingredients = new List<Ingredients>
                {Ingredients.DomatesSos, Ingredients.Mozzarella},
                DoughThickness = "Thin", PizzaSize = "Large", PizzaPrice = 190
                }
            };
        }

        public void Add(Pizza entity)
        {
            pizzas.Add(entity);
        }

        public List<Pizza> GetAll()
        {
            return pizzas;
        }
    }
}
