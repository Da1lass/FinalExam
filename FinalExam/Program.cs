using System.IO;

// Question1();
// Question2();
// Question3();
// Question4();
// Question5();
//Question6();
//Question7();
//Question8();
//Question9();
//Question10();
//Question11();
//Question12();
//Question13();
//Question14();
Question15();

static void Question1() //question one
{
    System.Console.WriteLine("Welcome to CSCI1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress\"");
    System.Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quanitity = 3;
    double price =2.49;
    bool inStock = true;

    System.Console.WriteLine($"Item: {itemName}");
    System.Console.WriteLine($"Quantity: {quanitity}");
    System.Console.WriteLine($"Price: {price}");
    System.Console.WriteLine($"In stock: {inStock}");
}

static void Question3()
{
    System.Console.Write("What is your name? ");
    string name = System.Console.ReadLine()!;
    System.Console.Write("How old are you? ");
    int age = Convert.ToInt32(System.Console.ReadLine());
    System.Console.WriteLine($"Hello {name}! Next year you will be {age+1}");

}

static void Question4()
{
    System.Console.Write("First whole number: ");
    int wholeNumber1 = Convert.ToInt32(System.Console.ReadLine());
    System.Console.Write("Second whole number: ");
    int wholeNumber2 = Convert.ToInt32(System.Console.ReadLine());
    System.Console.WriteLine($"{wholeNumber1} + {wholeNumber2} = {wholeNumber1+wholeNumber2}");
    System.Console.WriteLine($"{wholeNumber1} - {wholeNumber2} = {wholeNumber1-wholeNumber2}");
    System.Console.WriteLine($"{wholeNumber1} * {wholeNumber2} = {wholeNumber1*wholeNumber2}");
    System.Console.WriteLine($"{wholeNumber1} / {wholeNumber2} = {wholeNumber1/wholeNumber2}");
    System.Console.WriteLine($"{wholeNumber1} % {wholeNumber2} = {wholeNumber1%wholeNumber2}");
}

static void Question5()
{
    System.Console.Write("Radius of the circle: ");
    double radius = Convert.ToDouble(System.Console.ReadLine());
    System.Console.WriteLine($"Area: {Math.Round(Math.PI * Math.Pow(radius, 2), 2)}");
}

static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = Convert.ToInt32(System.Console.ReadLine());
    if (score >= 90)
    {
        System.Console.WriteLine("Your grade is A.");
    }
    else if (score < 90 && score >= 80)
    {
        System.Console.WriteLine("Your grade is B.");
    }
    else if (score < 80 && score >= 70)
    {
        System.Console.WriteLine("Your grade is C.");
    }
    else if (score < 70 && score >= 60)
    {
        System.Console.WriteLine("Your grade is D.");
    }
    else //anything between 59 and 0 is failing
    {
        System.Console.WriteLine("Your grade is F");
    }
}

static void Question7()
{
    System.Console.Write("Enter your age: ");
    int age = Convert.ToInt32(System.Console.ReadLine());
    if (age > 12 && age < 20)
    {
        System.Console.WriteLine("You are a teenager.");
        System.Console.WriteLine("You pay the regular ticket price.");
    }
    else if (age < 13 || age >= 65 )
    {
        System.Console.WriteLine("You are not a teenager.");
        System.Console.WriteLine("You get the discounted ticket price.");
    }
}

static void Question8()
{
    System.Console.Write("Enter the magic word: ");
    string magicWordSubmission = System.Console.ReadLine()!;
    int loopCount = 1;
    if (!magicWordSubmission.ToLower().Equals("please"))
    {
        while (!magicWordSubmission.ToLower().Equals("please"))
        {
            System.Console.Write("Try again: ");
            magicWordSubmission = System.Console.ReadLine()!;
            loopCount++;
        }
    }
    System.Console.WriteLine($"Correct! It took you {loopCount} attempts.");
}

static void Question9()
{
    System.Console.Write("Enter a positive whole number: ");
    int positiveNumber = Convert.ToInt32(System.Console.ReadLine());
    int sumOfNumbers = 0;
    for (int i = 0; i <= positiveNumber; i++)
    {
        sumOfNumbers += i;
    }
    System.Console.WriteLine($"The sum of the numbers from 1 to {positiveNumber} is {sumOfNumbers}");
}

static void Question10()
{
    
    char loopGoAgain = 'y';
    double number;
    do
    {
        System.Console.Write("Enter a number: ");
        number = Convert.ToDouble(System.Console.ReadLine());
        System.Console.WriteLine($"{number} doubled is {number*2}");
        System.Console.Write("Go again? (y/n) ");
        loopGoAgain = Convert.ToChar(System.Console.ReadLine()!);
    } while (Char.ToLower(loopGoAgain).Equals('y'));
    System.Console.WriteLine("Goodbye!");
}

static void Question11()
{
    System.Console.Write("How many rows? ");
    int rows = Convert.ToInt32(System.Console.ReadLine());
    string star = "*";
    for (int i = 0; i <= rows; i++)
    {
        System.Console.WriteLine(star.PadRight(i, '*')); }
}

static void Question12()
{
    System.Console.Write("Temperature in Celscius: ");
    double celsiusTemp = Convert.ToDouble(System.Console.ReadLine());
    double fahrenheitTemp = CelsiusToFahrenheit(celsiusTemp);
    System.Console.WriteLine($"{celsiusTemp} Celsius is {Math.Round(fahrenheitTemp, 1)} Fahrenheit.");
}

static double CelsiusToFahrenheit(double temperature)
{
    return ((temperature * 9)/5)+32;
}

static void Question13()
{
    int[] numbers = new int[5];
    for (int i = 0; i <= numbers.Length-1; i++)
    {
        System.Console.Write($"Enter number {i+1}: ");
        numbers[i] = Convert.ToInt32(System.Console.ReadLine());
    }
    System.Console.WriteLine("In reverse order:");
    for (int i = numbers.Length-1; i >= 0; i--)
    {
        System.Console.WriteLine(numbers[i]);
    }
}

static void Question14()
{
    System.Console.Write("Enter a word: ");
    string word = System.Console.ReadLine()!;
    System.Console.WriteLine($"Length: {word.Length}");
    System.Console.WriteLine($"Uppercase: {word.ToUpper()}");
    System.Console.WriteLine($"First letter: {word.Substring(0,1)}");
    System.Console.WriteLine($"Last letter: {word.Substring(word.Length-1)}");
}

static void Question15()
{
    string projectFolder = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    Directory.SetCurrentDirectory(projectFolder);
    const string FOODS = "foods.txt";
    string[] foods = new string[3];
    for (int i = 0; i <= foods.Length-1; i++)
    {
        System.Console.Write($"Favorite food {i+1}: ");
        foods[i] = System.Console.ReadLine()!;
    }
    File.AppendAllLines(FOODS, foods);
    Console.WriteLine(File.ReadAllText(FOODS));
}