using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main(string[] args)
    {
        string decyzjaUzytkownika;
        Console.WriteLine("Kompresja - C, Wypakowac - E");
        decyzjaUzytkownika = Console.ReadLine();
        switch (decyzjaUzytkownika)
        {
            case "C":
                try
                {
                    Console.WriteLine("Podaj nazwe katalogu do kompresji");
                    string filePath = Console.ReadLine();
                    string startPath = @".\" + filePath;
                    string zipPath = @".\" + filePath + ".zip";
                    ZipFile.CreateFromDirectory(startPath, zipPath);
                    Console.WriteLine(zipPath);

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;
            case "E":
                try
                {
                    Console.WriteLine("Podaj nazwe skompresowanego pliku");
                    string filePath = Console.ReadLine();
                    string zipPath = @".\" + filePath;
                    string extractPath = @".\extracted_" + filePath;
                    ZipFile.ExtractToDirectory(zipPath, extractPath);
                    Console.WriteLine(extractPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;
        }
    }
}
