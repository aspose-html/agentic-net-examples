// Load an HTML file from local storage and convert it to Markdown using default Converter settings.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "output.md";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1><p>This is a sample HTML file.</p></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Convert HTML to Markdown using default settings
            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, savePath);

            Console.WriteLine("Conversion completed. Markdown saved at " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}