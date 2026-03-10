using ConfigVersionUpdater;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

public class Program
{
    public static void Main(string[] args)
    {
        string directory = "";
        string oldVersion = "6.0.3.7";
        string newVersion = "6.0.3.8";

        var updater = new VersionReplacer(directory, oldVersion, newVersion);
        IReadOnlyList<string> modified = updater.Run();

        if (modified.Count == 0)
        {
            Console.WriteLine("No files were updated.");
        }
        else
        {
            Console.WriteLine($"Updated {modified.Count} file(s):");
            foreach (string path in modified)
            {
                Console.WriteLine($"\t{path}");
            }
        }
    }
}