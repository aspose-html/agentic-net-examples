// Convert a list of HTML sources to MHTML outputs using MHTMLSaveOptions within a foreach loop.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file paths
            string[] htmlSources = new string[]
            {
                "sample1.html",
                "sample2.html"
            };

            // Ensure sample HTML files exist
            foreach (string sourcePath in htmlSources)
            {
                if (!File.Exists(sourcePath))
                {
                    string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Sample Content</h1></body></html>";
                    File.WriteAllText(sourcePath, sampleContent);
                }
            }

            // Convert each HTML file to MHTML
            foreach (string sourcePath in htmlSources)
            {
                var options = new Aspose.Html.Saving.MHTMLSaveOptions();
                string outputPath = Path.ChangeExtension(sourcePath, ".mht");
                Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);
                Console.WriteLine($"Converted '{sourcePath}' to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}