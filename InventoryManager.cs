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
    /// Renamed filterByType to CountByType persisting pascal casing, refactored to using expression-bodied member and lambda expression and ensuring that the method name is aligned with the method function to improve mantainability
    /// Changed parameter name from t to Type for maintainability and readability as it is more descriptive
    /// Added the more descriptive parameter names to the members of the Product constructor for code maintainablity and readability.
    /// Declared event LowStockDetected to track when a product quantity is below 10
    /// Renamed checkQty to CheckStock and raise event for ALL event listeners
    /// Used the generic method (Add item) for type safety and enforces Open & close Liskov subsitution principle while supporting the Don't repeat yourself principle
    /// readonly prevent the modifications and enforces encapsulation
    /// </summary>
    public class InventoryManager
    {
        private readonly List<Product> _items = [];
        private readonly HashSet<string> _names = [];
        public event Action<Product>? LowStockDetected;
        public bool AddItem<T>(T item) where T : Product
        {
            if (!_names.Add(item.Name))
            {
                return false;
                
            }
            else
            {
                _items.Add(item);
                return true;
            }

        }

        public List<Product> GetItems<T>() // Method signature will change to match the new data type of items
        {
            return _items;
        }
        // Renamed to CountByType
        public int CountByType(string type) => _items.Count(product => product.Type == type); // Use pascal casing for method name

        public void CheckStock(int Threshold = 10) /// Replace by using eventhandler
        {
            foreach (var item in _items)
            {
                //Product p = (Product)i;
                if (item.Quantity < Threshold) // Invoke event
                {
                    LowStockDetected?.Invoke(item);//Raises event for ALL listener
                    

                }
            }
        }
        //added new method to get all item types in the inventory
        public List<string> GetTypes<T>(List<Product> Product) // Method signature will change to match the new data type of items
        {
            List<string> types = new List<string>();
            foreach (var item in Product)
            {
                types.Add(item.Type);
            }
            return types;
        }
    }
}

