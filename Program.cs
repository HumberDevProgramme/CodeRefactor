using CodeRefactor;
//using static CodeRefactor.OriginalClass;


//Original Intern's functions

/// <summary>
///Use var as sugar syntax i.e. declared the manager of type var.
///Add product items to inventory and initialised record properties during product record object instatiation
///Calling the event to print the alert message when the quantity of an item is below than threshold 10
///Print the count of the Electronics Item's type
///Call the CheckStock method which triggered the event and notify the subscribers about the particular Item name and the quantity which is below the threshold
/// </summary>
public class Program
{
    public static void Main()
    {
        var manager = new InventoryManager();
        manager.LowStockDetected+=item=>Console.WriteLine("LOW!!: " + item.Name + " Quantity = " + item.Quantity);
        manager.AddItem(new Product { Name = "Milk", Type = "Food", Price = 5.0, Quantity = 8 });
        manager.AddItem(new Product { Name = "Laptop", Type = "Electronics", Price = 900.0, Quantity = 2 });
        manager.AddItem(new Product { Name = "Mouse", Type = "Electronics", Price = 20.0, Quantity = 40 });
        bool addSuccessful = manager.AddItem(new Product { Name = "Mouse", Type = "Electronics", Price = 20.0, Quantity = 40 });// Will not be added to inventory because duplicate type
        Console.WriteLine(manager.CountByType("Electronics"));
        manager.CheckStock();

        //OLD Code
        // 
        // InventoryManager inv = new InventoryManager();
        // inv.AddItem(new ProductClass("Milk", "Food", 5.0, 8));
        // inv.AddItem(new ProductClass("Laptop", "Elec", 900.0, 2));
        // inv.AddItem(new ProductClass("Mouse", "Elec", 20.0, 40));
        // Console.WriteLine(inv.filterByType("Elec"));
        // inv.CheckQty();


    }
}