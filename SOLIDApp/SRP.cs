// SRP(Single Responsibility Principle)
// A class should have only one reason to change

// Baker's role
// 1. Bake bread
// 2. Manage bakery inventory
// 3. Order supplies
// 4. Serve customers
// 5. Clean the bakery

class BreadBaker
{
    public void BakeBread()
    {
        Console.WriteLine("Baking high-quality bread...");
    }
}

class InventoryManager
{
    public void ManageInventory()
    {
        Console.WriteLine("Managing Inventory...");
    }
}

class SupplyOrder
{
    public void OrderSupplies()
    {
        Console.WriteLine("Ordering supplies...");
    }
}

class CustomerService
{
    public void ServeCustomer()
    {
        Console.WriteLine("Serving customers...");
    }
}

class BakeryCleaner
{
    public void CleanBakery()
    {
        Console.WriteLine("Cleaning the bakery...");
    }
}