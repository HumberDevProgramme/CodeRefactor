using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CodeRefactor
{
    internal class OriginalClass
    {

        public class ProductClass
        {
            public string name;
            public string type;
            public double price;
            public int qty;
            public ProductClass(string n, string t, double p, int q)
            {
                name = n;
                type = t;
                price = p;
                qty = q;
            }
        }
        public class InventoryManager
        {
            public ArrayList items = new ArrayList();
            public void AddItem(object x)
            {
                items.Add(x);
            }
            public ArrayList GetItems()
            {
                return items;
            }
            public int filterByType(string t)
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
