using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static CodeRefactor.OriginalClass;

namespace CodeRefactor
{
    /// <summary>
    /// Change items ArrayList to HashSet to leverage unique item functionality
    /// Change the AddItem method to a generic method that accepts a reference type Product
    /// Created events to listen and get notifications when an item has been added to the inventory
    /// Renamed filterByType to CountByType persisting pascal casing, refactored to using lamda functions(express bodied) and ensuring that the method name is aligned with the method function to improve mantainability
    /// Changed parameter name from t to Type for maintainability and readability as it is more descriptive
    /// Added the more descriptive parameter names to the members of the Product constructor for code maintainablity and readability.
    /// </summary>
    public class InventoryManager
    {
        private HashSet<Product> _items = [];//Change to HashSet or Dictionary
        //public void AddItem(Product x) => _items.Add(x); // Change to a generic method
        public event Action<Product>? InventoryChanged;
        public bool AddItem<T>(T item) where T: Product
        {
            return _items.Add(item);
        }

        // Renamed to CountByType
        public int CountByType(string type) => _items.Count(p => p.Type == type); // Use pascal casing for method name
        
        public void CheckQty() /// Replace by using eventhandle
        {
            foreach (var i in _items)
            {
                Product p = (Product)i;
                if (p.Quantity < 10)
                {
                    Console.WriteLine("LOW!!!: " + p.Name + " q=" + p.Quantity);
                }
            }
        }
    }
}
