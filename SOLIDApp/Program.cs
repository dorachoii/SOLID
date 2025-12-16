// 1. SRP Sample

BreadBaker breadBaker = new BreadBaker();
InventoryManager inventoryManager = new InventoryManager();
SupplyOrder supplyOrder = new SupplyOrder();
CustomerService customerService = new CustomerService();
BakeryCleaner bakeryCleaner = new BakeryCleaner();

breadBaker.BakeBread();
inventoryManager.ManageInventory();
supplyOrder.OrderSupplies();
customerService.ServeCustomer();
bakeryCleaner.CleanBakery();

Console.WriteLine();

// 2. OCP Sample

CreditCardPaymentProcessor cardProcessor = new CreditCardPaymentProcessor();
PayPalPaymentProcessor payPalProcessor = new PayPalPaymentProcessor();

cardProcessor.ProcessPayment(100);
payPalProcessor.ProcessPayment(50);

Console.WriteLine();

// 3. LSP Sample

Square square = new Square(2);
Console.WriteLine($"Square height: {square.GetHeight()}, Area: {square.Area()}");

Console.WriteLine();

// 4. ISP Sample

VegetarianMenu vegMenu = new VegetarianMenu();
NonVegetarianMenu nonVegMenu = new NonVegetarianMenu();
DrinkMenu drinkMenu = new DrinkMenu();

MenuDisplay.DisplayVegetarianMenu(vegMenu);
MenuDisplay.DisplayNonVegetarianMenu(nonVegMenu);

Console.WriteLine();

// 5. DIP Sample
GitVersionControl git = new GitVersionControl();
DevelopmentTeam team = new DevelopmentTeam(git);

team.makeCommit("Initial Commit");
team.performPush();
team.performPull();
