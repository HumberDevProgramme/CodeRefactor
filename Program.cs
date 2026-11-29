using CodeRefactor;
//using static CodeRefactor.OriginalClass;


//Original Intern's functions

/// <summary>
///Use var as sugar syntax i.e. declared the manager of type var.
///Add product items to inventory and initialised record properties during product record object instatiation
///Calling the event to print the alert message when the quantity of an item is below than threshold 10
///Print the count of the Electronics Item's type
///Call the CheckStock method which triggered the event and notify the subscribers about the particular Item name and the quantity which is below the threshold
/// Declared Low Stock Threshold as a constant variable and then pass it to CheckStock so the low-stock limit is explicit and can be changed without editing the Inventory manager class.
/// Replaced, Console.WriteLine($"{manager.CountItems(p => p.Type == "Electronics")}"); with a foreach loop that prints the quantity for ALL types instead of just 1 removes the dependency on developer
/// </summary>
public class Program
{
    const int LowStockThreshold = 10;
    public static void Main()
    {
        var manager = new InventoryManager();

        // Event Listeners - subscription
        
        manager.LowStockDetected += (item,threshold) => Console.WriteLine($"LOW!!:  {item.Name} Quantity =  {item.Quantity} is below threshold {threshold} \n");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Firing duplicate item Event Message...\n");
        Console.ResetColor();
        
        manager.DuplicateRejected += item => Console.WriteLine($"REJECTED : {item.Name} already exists in Inventory. Please update it instead !\n");

        manager.AddItem(new Product { Name = "Milk", Type = "Food", Price = 5.0m, Quantity = 8 });
        
        manager.AddItem(new Product { Name = "Laptop", Type = "Electronics", Price = 900.0m, Quantity = 2 });
        //Console.WriteLine("Firing Low Stock Event Message...\n");
        manager.AddItem(new Product { Name = "Mouse", Type = "Electronics", Price = 20.0m, Quantity = 40 });
        manager.AddItem(new Product { Name = "Mouse", Type = "Electronics", Price = 20.0m, Quantity = 40 });// Will not be added to inventory because duplicate product Name i.e. Mouse

        // Display current inventory quantity for all product types instead of only 1 because if the end users want a different type the Developer would have to modify the code
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Inventory Stock Listing\n");
        Console.ResetColor();
        foreach (var productType in manager.Items.Select(p => p.Type).Distinct())
        {
            int count = manager.CountItems(p => p.Type == productType);
            Console.WriteLine($"{productType} Product Type has {count} item(s) in the inventory\n");
        }

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Firing Low Stock Event Message...\n");
        Console.ResetColor();
        manager.CheckStock(LowStockThreshold);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Firing Low Stock Event Message for different threshold value...\n");
        Console.ResetColor();
        manager.CheckStock(6);// Laptop - Only 2 in inventory
       
    }
}