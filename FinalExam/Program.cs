//Question1();
//Question2();
Question3();



static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI1 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress\"");
    System.Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;

    System.Console.WriteLine($"Item: {itemName}");
    System.Console.WriteLine($"Quantity: {quantity}");
    System.Console.WriteLine($"Price: {price}");
    System.Console.WriteLine($"In stock: {inStock}");

}

static void Question3()
{
    System.Console.Write("What is your name? ");
    string name = Console.ReadLine()!;
    System.Console.Write("How old are you? ");
    int age = Convert.ToInt32(Console.ReadLine());
    System.Console.WriteLine($"Hello, {name}! Next year you will be {age + 1}.");
}