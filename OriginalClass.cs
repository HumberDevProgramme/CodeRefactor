using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CodeRefactor
{
    internal class OriginalClass
    {

        public class ProductClass // Rename to Product and change to a record ????
        {
            //properties should use Pascal Case
            public string name; // Set to Required property
            public string type; //Set to Required property
            public double price;
            public int qty; // Set to Required property
            public ProductClass(string n, string t, double p, int q) //Parameters must have meaningful names
            {
                name = n;
                type = t;
                price = p;
                qty = q;
            }
        }
        public class InventoryManager
        {
            public ArrayList items = new ArrayList();//Change to HashSet or Dictionary
            public void AddItem(object x) // Change to a generic method
            {
                items.Add(x);
            }
            public ArrayList GetItems() // Method signature will change to match the new data type of items
            {
                return items;
            }
            // Find items based on the item type
            //
            public int filterByType(string t) // Use pascal casing for method name
            {
                int c = 0;
                foreach (var i in items)
                {
                    ProductClass pr = (ProductClass)i;
                    if (pr.type == t)
                    {
                        c++;
                    }
                }
                return c;
            }
            public void CheckQty()
            {
                foreach (var i in items)
                {
                    ProductClass p = (ProductClass)i;
                    if (p.qty < 10)
                    {
                        Console.WriteLine("LOW!!!: " + p.name + " q=" + p.qty);
                    }
                }
            }
        }
    }
}
