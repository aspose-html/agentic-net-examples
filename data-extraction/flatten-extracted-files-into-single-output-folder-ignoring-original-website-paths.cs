// Flatten all extracted files into a single output folder, ignoring original website paths.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Input ZIP files (replace with actual paths as needed)
            string[] zipPaths = new string[]
            {
                "sample1.zip",
                "sample2.zip"
            };

            // Output folder where all extracted HTML files will be flattened
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "FlattenedOutput");
            Directory.CreateDirectory(outputFolder);

            foreach (string zipPath in zipPaths)
            {
                using (FileStream zipStream = File.OpenRead(zipPath))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        if (entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
                            entry.FullName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                        {
                            // Ignore original path, place file directly in output folder
                            string fileName = Path.GetFileName(entry.FullName);
                            string destinationPath = Path.Combine(outputFolder, fileName);
                            entry.ExtractToFile(destinationPath, true);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}