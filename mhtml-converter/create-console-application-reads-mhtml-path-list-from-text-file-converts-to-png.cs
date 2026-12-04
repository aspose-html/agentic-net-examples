// Create a console application that reads a list of MHTML paths from a text file and converts each to PNG.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string listPath = "mhtml_list.txt";

            if (!File.Exists(listPath))
            {
                // Create a sample list file with one entry
                File.WriteAllText(listPath, "sample.mhtml");
                // Create a minimal sample MHTML file (empty content for demonstration)
                File.WriteAllText("sample.mhtml", "");
            }

            foreach (string line in File.ReadAllLines(listPath))
            {
                string mhtmlPath = line.Trim();
                if (string.IsNullOrEmpty(mhtmlPath))
                    continue;

                if (!File.Exists(mhtmlPath))
                {
                    Console.WriteLine($"File not found: {mhtmlPath}");
                    continue;
                }

                using (Stream stream = File.OpenRead(mhtmlPath))
                {
                    string outputPath = Path.ChangeExtension(mhtmlPath, ".png");
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    Console.WriteLine($"Converted '{mhtmlPath}' to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}