using System;
using System.Collections;

namespace CodeRefactor
{
    /// <summary>
    /// Change items ArrayList to HashSet to leverage unique item functionality
    /// Change the AddItem method to a generic method that accepts a reference type Product
    /// Renamed filterByType to CountItems persisting pascalcasing. 
    /// CountItems - Added CountItems(Func<Product, bool>) so callers can pass any condition as a lambda instead of needing a separate hardcoded method for each criterion in the future.
    /// CountItems is now an expression-bodied method that accepts a Func<Product, bool> delegate. Callers pass lambda expressions such as p => p.Type == "Electronics" to define the condition.
    /// CountItems(Func<Product, bool>) and the events follow the Open/Closed principle: new conditions and new subscribers can be added without modifying InventoryManager. Because AddItem accepts T : Product, a derived record can be used anywhere a Product is expected, in line with Liskov substitution
    /// Declared event LowStockDetected to track when a product quantity is below the threshold passed in
    /// Declared second event, DuplicateRejected to track for rejected product items
    /// Renamed checkQty to CheckStock and raise event for ALL event listeners
    /// Changed Add item to a generic method to allow type safety
    /// _items and _names - readonly prevents modifications and enforces encapsulation
    /// Replaced GetItems(), which exposed the internal list, with a read-only Items property so callers can read the inventory but cannot modify it directly.
    /// I used AsReadOnly() so that Items cannot be cast back to List<Product>, which keeps all modifications going through AddItem and its validation and not Add();
    /// Replaced the hardcoded 10 in CheckStock with a threshold parameter, defined as a named constant in Main, so the low-stock limit is explicit and can be changed without editing the inventory manager class
    /// </summary>

    public class InventoryManager
    {
        private readonly List<Product> _items = [];
        private readonly HashSet<string> _names = new(StringComparer.OrdinalIgnoreCase);//Case Insensitive
        public event Action<Product, int>? LowStockDetected; //passes threshold to subscriber(s)
        public event Action<Product>? DuplicateRejected;
        public bool AddItem<T>(T item) where T : Product
        {
            ArgumentNullException.ThrowIfNull(item);

            if (item is not { Quantity: >= 0, Price: >= 0 })   // pattern matching
                return false;
            if (!_names.Add(item.Name))
            {
                DuplicateRejected?.Invoke(item);               // second event firing
                return false;
            }
            _items.Add(item);
            return true;
        }

        public IReadOnlyList<Product> Items => _items.AsReadOnly(); // Replaces GetItem()
        
        public int CountItems(Func<Product, bool> predicate) => _items.Count(predicate); // Use PascalCase for method name and Renamed to CountItems

        public void CheckStock(int threshold) // Replace by using eventhandler
        {
            foreach (var item in _items)
            {
                //Product p = (Product)i;
                if (item.Quantity < threshold) // Invoke event
                {
                    LowStockDetected?.Invoke(item,threshold);//Raises event for ALL listener
                }
            }
        }
    }
}

