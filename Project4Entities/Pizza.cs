using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4Entities
{
    public class Pizza : IEntitiy
    {
        public int PizzaId { get; set; }
        public int CustomerId { get; set; }
        public string PizzaName { get; set; }
        public List<Ingredients> Ingredients { get; set; }
        public string DoughThickness { get; set; }
        public string PizzaSize { get; set; }
        public decimal PizzaPrice { get; set; }

    }

    public enum Ingredients
    {
        DomatesSos,
        Mozzarella,
        Mantar,
        Pastırma,
        AdabellaSos,
        Kıyma,
        Soğan,
        Cheddar,
        Jalapeno,
        Bonfile,
        Biber,
        Sucuk,
        Tavuk
    }

   
}
