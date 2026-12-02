//Question1();
//Question2();
//Question3();
//Question4();
//Question5();
//Question6();
//Question7();
//Question8();
//Question9();
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security;

//Question10();
//Question11();
//Question12();
//Question13();
//Question14();
Question15();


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

static void Question4()
{
    System.Console.Write("First whole number: ");
    int num1 = Convert.ToInt32(Console.ReadLine());
    System.Console.Write("Second whole number: ");
    int num2 = Convert.ToInt32(Console.ReadLine());

    int add = num1 + num2;
    int sub = num1 - num2;
    int mult = num1 * num2;
    int div = num1 / num2;
    int mod = num1 % num2;

    System.Console.WriteLine($"{num1} + {num2} = {add}");
    System.Console.WriteLine($"{num1} - {num2} = {sub}");

    System.Console.WriteLine($"{num1} * {num2} = {mult}");

    System.Console.WriteLine($"{num1} / {num2} = {div}");

    System.Console.WriteLine($"{num1} % {num2} = {mod}");


}

static void Question5()
{
    System.Console.Write("Radius of the circle: ");
    double rad = Convert.ToInt32(Console.ReadLine());

    double radSquared = Math.Pow(rad, 2);
    double area = Math.PI * radSquared;

    System.Console.WriteLine($"Area: {area:F2}");

}

static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());

    if (score >=90)
    {
        System.Console.WriteLine($"Your grade is A.");
    }
    else if (score >=80)
    {
        System.Console.WriteLine($"Your grade is B.");
    }
    else if (score >= 70)
    {
        System.Console.WriteLine($"Your grade is C.");

    }
    else if (score >= 60)
    {
        System.Console.WriteLine($"Your grade is D.");
    
    }
    else
    {
        System.Console.WriteLine($"Your grade is F.");
    }
}

static void Question7()
{
    System.Console.Write("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());

    if (age >= 13 && age <= 19)
    {
        System.Console.WriteLine("You are a teenager.");
        System.Console.WriteLine("You pay the regular ticket price.");
    }

    if (age <= 12 || age >= 65)
    {
        System.Console.WriteLine("You are not a teenager.");
        System.Console.WriteLine("You get the discount ticket price.");
    }
}

static void Question8()
{
    System.Console.Write("Enter the magic word: ");
    string word = Console.ReadLine()!;
    int i = 1;
    while (word != "please")
    {
        i++;
        System.Console.Write("Try again: ");
        word = Console.ReadLine()!;

    }

    System.Console.WriteLine($"Correct! It took you {i} attempts.");
}

static void Question9()
{
    System.Console.Write("Enter a positive whole number: ");
    int num = Convert.ToInt32(Console.ReadLine());
    int total = 0;
    for (int i = 0; i <= num; i++)
    {
        total = total + i;
    }

    System.Console.WriteLine($"The sum of the numbers from 1 to {num} is {total}.");

}

static void Question10()
{
    string answer;
    do
    {
        System.Console.Write("Enter a number: ");
        double num = Convert.ToDouble(Console.ReadLine());
        double multTwo = num * 2;
        System.Console.WriteLine($"{num} doubled is {multTwo}.");
        System.Console.Write("Go again? (y/n): ");
        answer = Console.ReadLine()!;
        
    }while (answer == "y");
    System.Console.WriteLine("Goodbye!");
}

static void Question11()
{
    System.Console.Write("How many rows? ");
    int rows = Convert.ToInt32(Console.ReadLine());
    
    for (int i = 1; i <= rows; i++)
    {

        for (int s = 1; s<= i; s++)
        {
            System.Console.Write("*");
        }
        System.Console.WriteLine();
    }
}

static void Question12()
{
    System.Console.Write("Temperature in Celsius: ");
    double cels = Convert.ToDouble(Console.ReadLine());
    double fahr = CelsiusToFahrenheit(cels);
    System.Console.WriteLine($"{cels} Celsius is {fahr} Fahrenheit.");
}

static double CelsiusToFahrenheit(double temp)
{
    double conv = (temp * 9) / 5 + 32;
    return conv;
}


static void Question13()
{
    int[] num = new int[5];
    int c = 1;
    foreach (int n in num)
    {
        System.Console.Write($"Enter number {c}: ");
        num[c-1] = Convert.ToInt32(Console.ReadLine());
        c++;
    } 
    System.Console.WriteLine("In reverse order:");

    for(int i = num.Length - 1; i >= 0; i--)
    {
        System.Console.WriteLine(num[i]);
    }

}

static void Question14()
{
    System.Console.Write("Enter a word: ");
    string word = Console.ReadLine()!;

    char lastChar = word[word.Length - 1];

    System.Console.WriteLine($"Length: {word.Length}");
    System.Console.WriteLine($"Uppercase: {word.ToUpper()}");
    System.Console.WriteLine($"First letter: {word.Substring(0, 1)}");
    System.Console.WriteLine($"Last letter: {lastChar}");


}

static void Question15()
{
    string projectFolder = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    Directory.SetCurrentDirectory(projectFolder);


    string[] favs = new string[3];

    System.Console.Write("Favorite food 1: ");
    favs[0] = Console.ReadLine()!;
    System.Console.Write("Favorite food 2: ");
    favs[1] = Console.ReadLine()!;
    System.Console.Write("Favorite food 3: ");
    favs[2] = Console.ReadLine()!;

    File.WriteAllLines(projectFolder, favs);

    System.Console.WriteLine("Saved to foods.txt. Here is what the file contains:");


    

}