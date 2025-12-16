// ISP(Interfae Segregation Principle)
// do not force any client to implement an interface which is irrelevant to them

// Different Menu for Different types of customers
// Menu card for Vegetarian
// Menu card for General

interface IVegetarianMenu
{
    List<String> GetVegetarianItems();
}

interface INonVegetarianMenu
{
    List<String> GetNonVegetarianItems();
}

interface IDrinkMenu
{
    List<String> GetDrinkItems();
}

class VegetarianMenu: IVegetarianMenu
{
    public List<String> GetVegetarianItems()
    {
        return new List<String>{"Vegetable Curry","Vegetable Pizza", "Salad"};
    }
}

class NonVegetarianMenu: INonVegetarianMenu
{
    public List<String> GetNonVegetarianItems()
    {
        return new List<String>{"Chicken Curry","Cheeze Pizza", "MeatBall"};
    }
}

class DrinkMenu: IDrinkMenu
{
    public List<String> GetDrinkItems()
    {
        return new List<String>{"Orange Juice", "Water", "Sparkling"};
    }
}

class MenuDisplay
{
    public static void DisplayVegetarianMenu(IVegetarianMenu menu)
    {
        Console.Write("Vegetarian Menu: ");
        Console.WriteLine(string.Join(", ", menu.GetVegetarianItems()));
    }

    public static void DisplayNonVegetarianMenu(INonVegetarianMenu menu)
    {
        Console.Write("NonVegetarian Menu: ");
        Console.WriteLine(string.Join(", ", menu.GetNonVegetarianItems()));
    }
}
