using System;
using System.Collections.Generic;

interface IPayable
{
    void Pay();
}

class Invoice : IPayable
{
    private double amount;

    public Invoice(double amount)
    {
        this.amount = amount;
    }

    public void Pay()
    {
        Console.WriteLine(
            "Invoice payment processed: Rs. " + amount);
    }
}

class Salary : IPayable
{
    private double amount;

    public Salary(double amount)
    {
        this.amount = amount;
    }

    public void Pay()
    {
        Console.WriteLine(
            "Salary payment processed: Rs. " + amount);
    }
}

class Program
{
    static void Main()
    {
        List<IPayable> payments = new List<IPayable>();

        Console.Write("Enter number of payments: ");
        int n = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nPayment " + (i + 1));

            Console.WriteLine("1. Invoice");
            Console.WriteLine("2. Salary");

            Console.Write("Enter type: ");
            int type = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (type == 1)
            {
                payments.Add(new Invoice(amount));
            }
            else if (type == 2)
            {
                payments.Add(new Salary(amount));
            }
        }

        Console.WriteLine("\n--- Payments ---");

        foreach (IPayable payment in payments)
        {
            payment.Pay();
        }

        Console.ReadLine();
    }
}