using System;

class TemperatureSensor
{
    public delegate void TemperatureEventHandler(double temperature);

    public event TemperatureEventHandler TemperatureExceeded;

    private double threshold;

    public TemperatureSensor(double threshold)
    {
        this.threshold = threshold;
    }

    public void CheckTemperature(double temperature)
    {
        Console.WriteLine("Temperature: " + temperature + "°C");

        if (temperature > threshold)
        {
            TemperatureExceeded?.Invoke(temperature);
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter temperature threshold: ");
        double threshold =
            Convert.ToDouble(Console.ReadLine());

        TemperatureSensor sensor =
            new TemperatureSensor(threshold);

        sensor.TemperatureExceeded += TemperatureAlert;

        Console.Write("How many temperature readings? ");
        int n = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter temperature: ");

            double temperature =
                Convert.ToDouble(Console.ReadLine());

            sensor.CheckTemperature(temperature);
        }

        Console.ReadLine();
    }

    static void TemperatureAlert(double temperature)
    {
        Console.WriteLine(
            "WARNING! Temperature crossed the threshold.");
    }
}