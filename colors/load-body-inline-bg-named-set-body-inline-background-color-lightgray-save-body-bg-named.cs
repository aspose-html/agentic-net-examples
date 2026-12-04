// Load body_inline_bg_named.html, set <body> inline background-color to LightGray, save body_bg_named.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "body_inline_bg_named.html";
            string outputPath = "body_bg_named.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body>Sample content</body></html>");
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Modify the <body> inline background color
            var body = document.Body;
            if (body != null)
            {
                body.Style.BackgroundColor = "LightGray";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}