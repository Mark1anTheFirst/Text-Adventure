using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Inventory
    {
        /// <summary>
        /// Creert een Inventory object, waar alle items van de speler inzitten.
        /// </summary>
        public Inventory() {}
        //de lijst met items, die speler heeft;
        public List<Item> items = new List<Item>();
        //de lijst van mogelijke Item namen;
        public string[] possibleItems = {"picklock", "fretsaw", "fuse", "bulb", "ink ribbon", "wet matches", "dry matches", "main key", "key"};
        /// <summary>
        /// Print uit inventory;
        /// </summary>
        public void DisplayInventory() {
            for (int i = 0; i < 40; i++) {
                Console.Write("-");
            }
            Console.WriteLine("\nInventory:");
            foreach (Item item in items)
            {
                Console.WriteLine(item.name);
            }
            Console.ReadKey();
        }
        /// <summary>
        /// Voegt een item toe aan de items lijst.
        /// </summary>
        /// <param name="pItemName">naam van een Item</param>
        public void AddItem(string pItemName) {
            Item i = new Item(pItemName);
            items.Add(i);
            Console.WriteLine($"{i.name} has been added to your inventory");
        }
        /// <summary>
        /// Verdwijdert een item uit de items lijst.
        /// </summary>
        /// <param name="pItemName">naam van een Item</param>
        public void RemoveItem(string pItemName) {
            items.Remove(ItemFinder(pItemName));
            Console.WriteLine($"{pItemName} has been removed from your inventory");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pItemName">naam van een Item</param>
        /// <returns>Item met dezelfde naam</returns>
        public Item ItemFinder(string pItemName)
        {
            Item i = new Item(pItemName);
            foreach (Item item in items)
            {
                if (item.name == pItemName)
                {
                    i = item;
                }
            }
            return i;
        }
    }
}
