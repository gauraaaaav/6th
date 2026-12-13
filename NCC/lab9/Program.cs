using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputFile = "input.txt";
        string outputFile = "output.txt";

        try
        {
            // Create input file if it does not exist
            if (!File.Exists(inputFile))
            {
                Console.WriteLine("input.txt does not exist.");
                Console.WriteLine("Creating input.txt...");

                using (StreamWriter writer = new StreamWriter(inputFile))
                {
                    writer.WriteLine("Hello World");
                    writer.WriteLine("Welcome to C Sharp");
                    writer.WriteLine("NET Centric Computing");
                }
            }

            using (StreamReader reader = new StreamReader(inputFile))
            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    // Process the data
                    string processedLine = line.ToUpper();

                    writer.WriteLine(processedLine);
                }
            }

            Console.WriteLine("\nFile processed successfully.");
            Console.WriteLine("Output written to output.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Input file was not found.");
        }
        catch (IOException ex)
        {
            Console.WriteLine("File error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("File operation completed.");
        }

        Console.ReadLine();
    }
}