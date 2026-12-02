Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
Question10();
Question11();
Question12();
Question13();
Question14();
Question15();

static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress.\"");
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
    System.Console.WriteLine($"Price: {price.ToString("F2")}");
    System.Console.WriteLine($"In stock: {inStock}");
}

static void Question3()
{
    System.Console.WriteLine("What is your name?");
    string name = Console.ReadLine();
    System.Console.WriteLine("How old are you?");
    int age = int.Parse(Console.ReadLine());
    System.Console.WriteLine($"Hello, {name}! Next year you will be {age + 1}.");
}

static void Question4()
{
    System.Console.WriteLine("Please give me a whole number.");
    int num1 = int.Parse(Console.ReadLine());
    System.Console.WriteLine("Please give me a second whole number.");
    int num2 = int.Parse(Console.ReadLine());
    System.Console.WriteLine($"{num1 + num2}");
    System.Console.WriteLine($"{num1 - num2}");
    System.Console.WriteLine($"{num1 * num2}");
    System.Console.WriteLine($"{num1 / num2}");
    System.Console.WriteLine($"{num1 % num2}");
}

static void Question5()
{
    System.Console.WriteLine("Please give the radius of a circle.");
    int rad = int.Parse(Console.ReadLine());
    double radsq = Math.Pow(rad,  2);
    double area = Math.PI * radsq;
    System.Console.WriteLine($"Radius of the circle: {rad}");
    System.Console.WriteLine($"Area: {Math.Round(area, 2)}");
}

static void Question6()
{
    System.Console.WriteLine("Please enter your score.");
    int score = int.Parse(Console.ReadLine());
    if(score > 90)
    {
        System.Console.WriteLine("Your grade is an A.");
    }
    else if (score > 80)
    {
        System.Console.WriteLine("Your grade is a B.");
    }
    else if (score > 70)
    {
        System.Console.WriteLine("Your grade is a C.");
    }
    else if (score > 60)
    {
        System.Console.WriteLine("Your grade is a D.");
    }
    else
    {
        System.Console.WriteLine("Your score is a F.");
    }
}

static void Question7()
{
    System.Console.WriteLine("Please tell me your age.");
    int age = int.Parse(Console.ReadLine());
    if (age >= 13 && age <= 19)
    {
        System.Console.WriteLine("You are a teenager.");
    }
    else
    {
       System.Console.WriteLine("You are not a teenager."); 
    }

    if (age <= 12 || age >= 65)
    {
        System.Console.WriteLine("You get the discount ticket price.");
    }
    else
    {
        System.Console.WriteLine("You pay the regular ticket price.");
    }
}

static void Question8()
{
    System.Console.WriteLine("Enter the magic word:");
    string word = Console.ReadLine();
    int count = 1;
    while (word != "please")
    {
        System.Console.WriteLine("Try Again:");
        word = Console.ReadLine();
        count++;
        
    }
    System.Console.WriteLine($"Correct! It took you {count} attempts.");
}

static void Question9()
{
    System.Console.WriteLine("Please give me a positive whole number.");
    int num = int.Parse(Console.ReadLine());
    int total = 0;
    for(int i = 0; i <= num; i++)
    {
        total = i + total;
    }
    System.Console.WriteLine($"The sum of the numbers from 1 to {num} is {total}.");
}

static void Question10()
{
    char answer = 'y';
   do
   {
   System.Console.WriteLine("Enter a number:");
   double num = double.Parse(Console.ReadLine());
   System.Console.WriteLine($"{num} doubled is {num * 2}.");
   System.Console.WriteLine("Go again? (y/n):");
   answer = char.Parse(Console.ReadLine());
   }while(answer != 'n');
   System.Console.WriteLine("Goodbye!");
}

static void Question11()
{
    System.Console.WriteLine("Please give me a number of rows.");
    int rows = int.Parse(Console.ReadLine());
    for(int i = 1; i <= rows; i++)
    {
        for(int j = 1; j <= i; j++)
        {
            System.Console.Write("*");
        }
        System.Console.WriteLine();
    }
    
}

static double CelsiusToFahrenheit(double a)
{
    return ((a * 9)/5) + 32;
}

static void Question12()
{
    System.Console.WriteLine("Please give me a temperature in Celcius.");
    double temp = double.Parse(Console.ReadLine());
    double fTemp = CelsiusToFahrenheit(temp);
    System.Console.WriteLine($"{temp} Celsius is {fTemp.ToString("F1")} Fahrenheit.");
}

static void Question13()
{
    int[] numbers = new int[5];
    for(int i = 0; i < 5; i++)
    {
        System.Console.WriteLine($"Enter number {i + 1}: ");
        numbers[i] = int.Parse(Console.ReadLine());
    }
    System.Console.WriteLine("In reverse order: ");
    for(int j = numbers.Length - 1; j >= 0; j--)
        {
            System.Console.WriteLine($"{numbers[j]}");
        }

}

static void Question14()
{
    System.Console.WriteLine("Please give me a word: ");
    string word = Console.ReadLine();
    System.Console.WriteLine($"Length: {word.Length}");
    System.Console.WriteLine($"Uppercase: {word.ToUpper()}");
    System.Console.WriteLine($"First Letter: {word[0]}");
    System.Console.WriteLine($"Last letter: {word[word.Length - 1]}");
}

static void Question15()
{
    string projectFolder = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    Directory.SetCurrentDirectory(projectFolder);

    const string FOOD_FILE = "food.txt";
    string[] foods = new string[3];
    System.Console.WriteLine("I am now going to ask you for your top 3 favorite foods.");
    for(int i = 0; i < 3; i++)
    {
        System.Console.WriteLine($"Please enter favorite food number {i + 1}? ");
        foods[i] = Console.ReadLine();
    }
    File.WriteAllLines(FOOD_FILE, foods);
    System.Console.WriteLine("Saved to foods.txt. Here is what the file contains:");
    string[] storedFoods = File.ReadAllLines(FOOD_FILE);
    foreach (string food in storedFoods)
    {
        System.Console.WriteLine(food);
    }
}