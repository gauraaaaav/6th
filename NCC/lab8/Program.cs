using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        List<int> numbers = new List<int>();

        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter number " + (i + 1) + ": ");

            int number =
                Convert.ToInt32(Console.ReadLine());

            numbers.Add(number);
        }

        var result = numbers
            .Where(n => n % 2 == 0 && n > 10)
            .OrderByDescending(n => n);

        Console.WriteLine(
            "\nEven numbers greater than 10 in descending order:");

        foreach (int number in result)
        {
            Console.WriteLine(number);
        }

        Console.ReadLine();
    }
}