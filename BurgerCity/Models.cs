using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerCity
{
    public class Item
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Calories { get; set; }
        public decimal Price { get; set; }
        public int Discount { get; set; }
        public List<string> Toppings { get; set; } = new List<string>();
    }

    public class Order
    {
        public int Number { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public decimal Total => Items.Sum(i => i.Price);
        public string Status { get; set; } = "Новый";
        public DateTime Time { get; set; } = DateTime.Now;
    }

    public static class DataStore
    {
        public static List<Item> Menu = new List<Item>()
        {
            new Item { Name = "Классический бургер \"Сити\"", Description = "Говяжья котлета, свежие овощи, фирменный соус", Calories = 450, Price = 250 },
            new Item { Name = "Чизбургер \"Дабл Сити\"", Description = "Двойная котлета, двойной сыр чеддер", Calories = 620, Price = 350 },
            new Item { Name = "Куриный бургер \"Криспи\"", Description = "Хрустящее куриное филе в панировке", Calories = 480, Price = 280 },
            new Item { Name = "Картофель фри \"Сити-фри\"", Description = "С фирменной солью и соусами на выбор", Calories = 320, Price = 130 },
            new Item { Name = "Наггетсы \"Сити-байтс\" 6 шт", Description = "Куриное филе, соус барбекю или сырный", Calories = 350, Price = 190 },
            new Item { Name = "Крылышки \"Хот Сити\"", Description = "Острые куриные крылья в глазури", Calories = 410, Price = 270 },
            new Item { Name = "Милкшейк \"Сити-шейк\"", Description = "Ванильный, шоколадный или клубничный", Calories = 380, Price = 200 },
            new Item { Name = "Комбо \"Сити-микс\"", Description = "Бургер + фри + напиток по выгодной цене", Calories = 900, Price = 420 },
            new Item { Name = "Вегетарианский бургер \"Грин Сити\"", Description = "Котлета из нута и овощей", Calories = 390, Price = 290 },
            new Item { Name = "Десерт \"Сити-донат\"", Description = "Пончик с глазурью и посыпкой", Calories = 300, Price = 110 },
        };

        public static List<Order> Orders = new List<Order>();
        public static int NextOrderNumber = 1;

        public static List<Item> Cart = new List<Item>();

        public static Dictionary<string, decimal> ToppingPrices = new Dictionary<string, decimal>()
        {
            { "Сыр", 30 },
            { "Соус", 20 },
            { "Бекон", 50 },
            { "Огурцы", 15 },
            { "Халапеньо", 25 }
        };
    }
}

