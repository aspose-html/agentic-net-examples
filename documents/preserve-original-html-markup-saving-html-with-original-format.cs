// Preserve original HTML markup while saving as HTML using HTMLSaveOptions with Original format.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string savePath = "saved.html";

            // Create a minimal HTML file
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Save preserving the original markup
                document.Save(savePath, Aspose.Html.Saving.HTMLSaveFormat.Original);
            }

            Console.WriteLine($"HTML saved to '{savePath}' preserving original markup.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}