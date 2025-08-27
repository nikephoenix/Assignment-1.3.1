// See https://aka.ms/new-console-template for more information

// Write a program in C# to calculate area of triangle, square and rectangle. Write 3 different functions for each shape to take dimensions of figure and display the area. You may create menus.


using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n\nPick a shape to calculate area:\n");
            Console.WriteLine("\n1. Triangle");
            Console.WriteLine("\n2. Square");
            Console.WriteLine("\n3. Rectangle");
            Console.WriteLine("\n4. Exit");
            Console.Write("\nEnter your choice (1-4): ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CalculateTriangleArea();
                    break;
                case "2":
                    CalculateSquareArea();
                    break;
                case "3":
                    CalculateRectangleArea();
                    break;
                case "4":
                    Console.WriteLine("\nExiting the program...");
                    return;
                default:
                    Console.WriteLine("\nInvalid choice. Please try again.");
                    break;
            }
        }
    }

    // Helper: keep asking until the user enters a positive number
    // Uses the current culture so users can type 3,5 in locales that use commas.
    static double PositiveNumberCheck(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            // Treat null as invalid and keep looping
            if (input is null)
            {
                Console.WriteLine("Invalid choice. Please enter a positive number.");
                continue;
            }

            // Try parse with current culture (comma or dot depending on OS settings)
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Invalid choice. Please enter a positive number.");
        }
    }

    static void CalculateTriangleArea()
    {
        double baseLength = PositiveNumberCheck("\nEnter the base of the triangle: ");
        double height = PositiveNumberCheck("\nEnter the height of the triangle: ");
        double area = 0.5 * baseLength * height;
        Console.WriteLine($"\nArea: {area:F2}");
    }

    static void CalculateSquareArea()
    {
        double side = PositiveNumberCheck("\nEnter the side length of the square: ");
        double area = side * side;
        Console.WriteLine($"\nArea: {area:F2}");
    }

    static void CalculateRectangleArea()
    {
        double length = PositiveNumberCheck("\nEnter the length of the rectangle: ");
        double width = PositiveNumberCheck("\nEnter the width of the rectangle: ");
        double area = length * width;
        Console.WriteLine($"\nArea: {area:F2}");
    }
}