
/*
===========================================================
                C# BEGINNER LEARNING PROGRAM
===========================================================

This program demonstrates the fundamental concepts of C#.

HOW TO RUN:
1. Install the .NET SDK.
2. Create a console project:
      dotnet new console -n CSharpLearning
3. Open Program.cs.
4. Replace its contents with this code.
5. Run:
      dotnet run

IMPORTANT:
- Read the comments before reading the actual code.
- Run the program and observe the output.
- Change values and experiment with the examples.
*/

// =========================================================
// 1. TOP-LEVEL STATEMENTS
// =========================================================

// Modern C# allows us to write code without explicitly
// declaring a Program class or a Main() method.
//
// The compiler automatically generates the necessary
// Program class and entry-point method.
//
// These are called TOP-LEVEL STATEMENTS.

Console.WriteLine("WELCOME TO C# LEARNING!");
Console.WriteLine("========================");

// =========================================================
// 2. VARIABLES AND DATA TYPES
// =========================================================

// A variable is a named storage location for a value.
//
// Syntax:
// dataType variableName = value;

int age = 25;                       // Whole number
double height = 5.9;                // Decimal number
decimal salary = 45000.50m;         // Financial values
char grade = 'A';                   // Single character
string name = "Raven";              // Text
bool isLearning = true;             // True or false

// var allows the compiler to determine the data type
// from the assigned value.

var city = "Yamuna Nagar";

// Displaying variable values.

Console.WriteLine("\n--- VARIABLES ---");
Console.WriteLine($"Name: {name}");
Console.WriteLine($"Age: {age}");
Console.WriteLine($"Height: {height}");
Console.WriteLine($"Salary: {salary}");
Console.WriteLine($"Grade: {grade}");
Console.WriteLine($"Learning: {isLearning}");
Console.WriteLine($"City: {city}");

// =========================================================
// 3. CONSTANTS
// =========================================================

// A constant cannot be changed after declaration.

const double Pi = 3.14159;

Console.WriteLine("\n--- CONSTANTS ---");
Console.WriteLine($"Pi: {Pi}");

// =========================================================
// 4. USER INPUT AND OUTPUT
// =========================================================

// Console.WriteLine() displays text and moves to a new line.
// Console.Write() displays text without moving to a new line.
// Console.ReadLine() reads user input as a string.

Console.WriteLine("\n--- USER INPUT ---");

Console.Write("Enter your name: ");

string? userName = Console.ReadLine();

// The ? indicates that the variable can contain null.

if (string.IsNullOrWhiteSpace(userName))
{
    userName = "Guest";
}

Console.WriteLine($"Hello, {userName}!");

// =========================================================
// 5. TYPE CONVERSION
// =========================================================

// User input is generally received as a string.
// We convert it into another data type when necessary.

Console.Write("\nEnter your age: ");

string? ageInput = Console.ReadLine();

// int.TryParse() attempts to convert text into an integer.
// Unlike int.Parse(), it does not throw an exception
// when the input is invalid.

if (int.TryParse(ageInput, out int enteredAge))
{
    Console.WriteLine($"Next year you will be {enteredAge + 1}.");
}
else
{
    Console.WriteLine("Invalid age entered.");
}

// Other conversion examples:

double number = 10.75;
int convertedNumber = (int)number; // Explicit conversion

string numberText = "100";
int parsedNumber = int.Parse(numberText);

Console.WriteLine($"Converted number: {convertedNumber}");
Console.WriteLine($"Parsed number: {parsedNumber}");

// =========================================================
// 6. OPERATORS
// =========================================================

Console.WriteLine("\n--- OPERATORS ---");

int a = 20;
int b = 10;

// Arithmetic operators

Console.WriteLine(a + b); // Addition
Console.WriteLine(a - b); // Subtraction
Console.WriteLine(a * b); // Multiplication
Console.WriteLine(a / b); // Division
Console.WriteLine(a % b); // Remainder

// Comparison operators return true or false.

Console.WriteLine(a > b);
Console.WriteLine(a < b);
Console.WriteLine(a == b);
Console.WriteLine(a != b);

// Logical operators combine conditions.

bool firstCondition = true;
bool secondCondition = false;

Console.WriteLine(firstCondition && secondCondition); // AND
Console.WriteLine(firstCondition || secondCondition); // OR
Console.WriteLine(!firstCondition);                    // NOT

// =========================================================
// 7. CONDITIONAL STATEMENTS
// =========================================================

// if executes code when a condition is true.
// else if checks another condition.
// else executes when previous conditions are false.

Console.WriteLine("\n--- IF ELSE ---");

int marks = 85;

if (marks >= 90)
{
    Console.WriteLine("Excellent!");
}
else if (marks >= 60)
{
    Console.WriteLine("Good job!");
}
else
{
    Console.WriteLine("Keep practicing!");
}

// Switch selects an action based on a value.

Console.WriteLine("\n--- SWITCH ---");

int day = 3;

switch (day)
{
    case 1:
        Console.WriteLine("Monday");
        break;

    case 2:
        Console.WriteLine("Tuesday");
        break;

    case 3:
        Console.WriteLine("Wednesday");
        break;

    default:
        Console.WriteLine("Unknown day");
        break;
}

// =========================================================
// 8. LOOPS
// =========================================================

// A loop repeats a block of code.

// FOR LOOP:
// Useful when you know how many times to repeat.

Console.WriteLine("\n--- FOR LOOP ---");

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Number: {i}");
}

// WHILE LOOP:
// Repeats while the condition remains true.

Console.WriteLine("\n--- WHILE LOOP ---");

int counter = 1;

while (counter <= 3)
{
    Console.WriteLine(counter);
    counter++;
}

// DO-WHILE LOOP:
// Executes at least once, even if the condition is false.

Console.WriteLine("\n--- DO WHILE ---");

int count = 1;

do
{
    Console.WriteLine(count);
    count++;
}
while (count <= 3);

// FOREACH LOOP:
// Iterates through every element in a collection.

Console.WriteLine("\n--- FOREACH LOOP ---");

string[] fruits = { "Apple", "Mango", "Orange" };

foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

// break terminates a loop.
// continue skips the current iteration.

// =========================================================
// 9. ARRAYS
// =========================================================

// An array stores multiple values of the same data type.
// Its size is fixed after creation.

Console.WriteLine("\n--- ARRAYS ---");

int[] numbers = { 10, 20, 30, 40, 50 };

// Array indexes start from ZERO.

Console.WriteLine(numbers[0]); // First element
Console.WriteLine(numbers[1]); // Second element

// Change an existing element.

numbers[0] = 100;

// Get the total number of elements.

Console.WriteLine($"Array length: {numbers.Length}");

// =========================================================
// 10. COLLECTIONS
// =========================================================

// A List is similar to an array but its size can change.

Console.WriteLine("\n--- LIST ---");

List<string> students = new List<string>();

students.Add("Rahul");
students.Add("Aman");
students.Add("Priya");

students.Remove("Aman");

foreach (string student in students)
{
    Console.WriteLine(student);
}

// Dictionary stores data in KEY-VALUE pairs.

Console.WriteLine("\n--- DICTIONARY ---");

Dictionary<string, int> studentMarks = new();

studentMarks.Add("Rahul", 85);
studentMarks.Add("Priya", 95);

Console.WriteLine(studentMarks["Rahul"]);

// =========================================================
// 11. METHODS
// =========================================================

// A method is a reusable block of code.
//
// Parameters are values passed into a method.
// A return type specifies the type of value returned.
//
// void means the method does not return a value.

Console.WriteLine("\n--- METHODS ---");

Greet("Sahil");

int result = Add(10, 20);

Console.WriteLine($"Addition result: {result}");

// Method with a default parameter.

GreetWithDefault();

// Method overloading:
// Multiple methods can have the same name but different
// parameter lists.

Console.WriteLine(Add(5, 10));
Console.WriteLine(Add(5.5, 10.5));

// Local functions are declared inside the top-level program.

void Greet(string personName)
{
    Console.WriteLine($"Hello, {personName}");
}

int Add(int x, int y)
{
    return x + y;
}

double Add(double x, double y)
{
    return x + y;
}

void GreetWithDefault(string personName = "Guest")
{
    Console.WriteLine($"Welcome, {personName}");
}

// =========================================================
// 12. CLASSES AND OBJECTS
// =========================================================

// A CLASS is a blueprint.
// An OBJECT is an instance of that class.
//
// For example:
// Class = Car design
// Object = An actual car created using that design.

Console.WriteLine("\n--- CLASSES AND OBJECTS ---");

Car myCar = new Car("Toyota", "Camry", 2025);

myCar.DisplayDetails();

// =========================================================
// 13. CONSTRUCTORS AND PROPERTIES
// =========================================================

// A constructor is a special method that runs when
// an object is created using the new keyword.
//
// Properties provide controlled access to class data.
//
// See the Car class below.

// =========================================================
// 14. INHERITANCE
// =========================================================

// Inheritance allows one class to reuse another class.
//
// ElectricCar inherits from Car.
// It receives the accessible functionality of Car.

Console.WriteLine("\n--- INHERITANCE ---");

ElectricCar myElectricCar =
    new ElectricCar("Tesla", "Model 3", 2025, 75);

myElectricCar.DisplayDetails();
myElectricCar.ShowBattery();

// =========================================================
// 15. INTERFACES
// =========================================================

// An interface defines a contract.
// A class implementing an interface must provide
// implementations for its required members.

Console.WriteLine("\n--- INTERFACES ---");

IPlayable musicPlayer = new MusicPlayer();

musicPlayer.Play();

// =========================================================
// 16. ENUMS
// =========================================================

// An enum represents a fixed set of named constants.

Console.WriteLine("\n--- ENUMS ---");

OrderStatus status = OrderStatus.Delivered;

Console.WriteLine($"Order status: {status}");

// =========================================================
// 17. EXCEPTION HANDLING
// =========================================================

// Exceptions are runtime errors that can interrupt
// normal program execution.
//
// try: Code that might cause an exception.
// catch: Handles the exception.
// finally: Executes whether an exception occurs or not.

Console.WriteLine("\n--- EXCEPTION HANDLING ---");

try
{
    int x = 10;
    int y = 0;

    int answer = x / y;

    Console.WriteLine(answer);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    Console.WriteLine("Calculation completed.");
}

// =========================================================
// 18. LINQ
// =========================================================

// LINQ = Language Integrated Query.
//
// LINQ helps filter, sort and transform collections.
// The following examples use method syntax.

Console.WriteLine("\n--- LINQ ---");

List<int> scores = new() { 45, 90, 65, 30, 85, 100 };

// Where filters elements based on a condition.

var passedScores = scores.Where(score => score >= 60);

// OrderBy sorts elements in ascending order.

var sortedScores = scores.OrderBy(score => score);

Console.WriteLine("Passed scores:");

foreach (int score in passedScores)
{
    Console.WriteLine(score);
}

Console.WriteLine("Sorted scores:");

foreach (int score in sortedScores)
{
    Console.WriteLine(score);
}

// =========================================================
// 19. NULLABLE TYPES
// =========================================================

// Normally, a value type such as int cannot store null.
// Adding ? makes it nullable.

Console.WriteLine("\n--- NULLABLE TYPES ---");

int? optionalAge = null;

if (optionalAge.HasValue)
{
    Console.WriteLine(optionalAge.Value);
}
else
{
    Console.WriteLine("Age is not available.");
}

// The ?? operator provides a fallback value.

int actualAge = optionalAge ?? 18;

Console.WriteLine($"Actual age: {actualAge}");

// =========================================================
// 20. FILE HANDLING
// =========================================================

// File class provides methods to read and write files.
// This example creates a small text file in the
// application's current working directory.

Console.WriteLine("\n--- FILE HANDLING ---");

string filePath = "learning.txt";

File.WriteAllText(filePath, "I am learning C#.");

string fileContent = File.ReadAllText(filePath);

Console.WriteLine(fileContent);

// =========================================================
// END OF PROGRAM
// =========================================================

Console.WriteLine("\n=================================");
Console.WriteLine("C# LEARNING PROGRAM COMPLETED!");
Console.WriteLine("=================================");


// =========================================================
// CLASS DEFINITIONS
// =========================================================

// Top-level statements must appear before type declarations.
// The classes below are declared after the top-level code.

public class Car
{
    // Properties store information about an object.

    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    // Constructor initializes an object.

    public Car(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    // A method describes an action an object can perform.

    public void DisplayDetails()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Year: {Year}");
    }
}


// =========================================================
// INHERITANCE EXAMPLE
// =========================================================

public class ElectricCar : Car
{
    public int BatteryCapacity { get; set; }

    // base() calls the parent class constructor.

    public ElectricCar(
        string brand,
        string model,
        int year,
        int batteryCapacity)
        : base(brand, model, year)
    {
        BatteryCapacity = batteryCapacity;
    }

    public void ShowBattery()
    {
        Console.WriteLine(
            $"Battery: {BatteryCapacity} kWh");
    }
}


// =========================================================
// INTERFACE EXAMPLE
// =========================================================

public interface IPlayable
{
    // An interface defines what a class must implement.

    void Play();
}

public class MusicPlayer : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Music is playing!");
    }
}


// =========================================================
// ENUM EXAMPLE
// =========================================================

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
