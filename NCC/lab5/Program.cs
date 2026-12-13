using System;

abstract class Employee
{
    public string Name { get; set; }

    public Employee(string name)
    {
        Name = name;
    }

    public abstract double CalculateSalary();
}

class Manager : Employee
{
    private double basicSalary;
    private double bonus;

    public Manager(string name, double basicSalary, double bonus)
        : base(name)
    {
        this.basicSalary = basicSalary;
        this.bonus = bonus;
    }

    public override double CalculateSalary()
    {
        return basicSalary + bonus;
    }
}

class Clerk : Employee
{
    private double basicSalary;

    public Clerk(string name, double basicSalary)
        : base(name)
    {
        this.basicSalary = basicSalary;
    }

    public override double CalculateSalary()
    {
        return basicSalary;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("1. Manager");
        Console.WriteLine("2. Clerk");

        Console.Write("Enter employee type: ");
        int choice = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter employee name: ");
        string name = Console.ReadLine();

        Employee employee;

        if (choice == 1)
        {
            Console.Write("Enter basic salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter bonus: ");
            double bonus = Convert.ToDouble(Console.ReadLine());

            employee = new Manager(name, salary, bonus);
        }
        else if (choice == 2)
        {
            Console.Write("Enter salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            employee = new Clerk(name, salary);
        }
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        Console.WriteLine(
            "\nEmployee Name: " + employee.Name);

        Console.WriteLine(
            "Calculated Salary: " + employee.CalculateSalary());

        Console.ReadLine();
    }
}