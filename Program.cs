using CodeRefactor;
using static CodeRefactor.OriginalClass;

//Original Intern's functions
public class Program
{
    public static void Main()
    {
        InventoryManager inv = new InventoryManager();
        inv.AddItem(new ProductClass("Milk", "Food", 5.0, 8));
        inv.AddItem(new ProductClass("Laptop", "Elec", 900.0, 2));
        inv.AddItem(new ProductClass("Mouse", "Elec", 20.0, 40));
        Console.WriteLine(inv.filterByType("Elec"));
        inv.CheckQty();
    }
}