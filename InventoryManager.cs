using System;
using System.Collections;

namespace CodeRefactor
{
    /// <summary>
    /// Changed the items ArrayList to a List&lt;Product&gt; and added a HashSet of product names to reject duplicates (case insensitive).
    /// Changed AddItem to a generic method that accepts a reference type Product (where T : Product) for type safety.
    /// AddItem validates with pattern matching: negative quantity or price is rejected.
    /// Renamed filterByType to CountItems, persisting PascalCase.
    /// CountItems is an expression-bodied method that accepts a Func&lt;Product, bool&gt; delegate, so callers can pass any condition
    /// as a lambda, such as p => p.Type == "Electronics", instead of needing a hardcoded method for each criterion.
    /// CountItems and the events follow the Open/Closed principle: new conditions and new subscribers can be added without
    /// modifying InventoryManager. Because AddItem accepts T : Product, a derived record can be used anywhere a Product is
    /// expected, in line with Liskov substitution.
    /// Declared event LowStockDetected to notify subscribers when a product quantity is below the threshold passed in.
    /// Declared a second event, DuplicateRejected, to notify subscribers when a product is rejected as a duplicate.
    /// Renamed checkQty to CheckStock, which raises the event for ALL listeners instead of printing.
    /// _items and _names are private readonly, so outside code cannot reach or replace them.
    /// Replaced GetItems(), which exposed the internal list, with a read-only Items property so callers can read the inventory
    /// but cannot modify it directly. AsReadOnly() stops Items from being cast back to List&lt;Product&gt;, so all changes go through
    /// AddItem and its validation.
    /// Replaced the hardcoded 10 in CheckStock with a threshold parameter, defined as a named constant in Main, so the
    /// low-stock limit is explicit and can be changed without editing the inventory manager class.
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

