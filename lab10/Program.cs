using System;
using System.Threading.Tasks;

class Program
{
    static async Task DownloadFile(string fileName)
    {
        Console.WriteLine(
            "Starting download: " + fileName);

        // Simulate downloading
        await Task.Delay(3000);

        Console.WriteLine(
            "Download completed: " + fileName);
    }

    static async Task Main()
    {
        Console.Write("Enter first file name: ");
        string file1 = Console.ReadLine();

        Console.Write("Enter second file name: ");
        string file2 = Console.ReadLine();

        Task download1 = DownloadFile(file1);
        Task download2 = DownloadFile(file2);

        await Task.WhenAll(download1, download2);

        Console.WriteLine(
            "\nBoth downloads are completed.");

        Console.ReadLine();
    }
}