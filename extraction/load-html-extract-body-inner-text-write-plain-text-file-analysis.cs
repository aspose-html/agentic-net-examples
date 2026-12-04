// Load HTML, extract the body's inner text and write it to a plain text file for analysis.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><p>This is a test.</p></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get body element
            Aspose.Html.HTMLElement body = document.Body;

            // Extract inner text
            string text = body.TextContent;

            // Output file path
            string outputPath = "body_text.txt";

            // Write text to file
            System.IO.File.WriteAllText(outputPath, text);

            Console.WriteLine($"Body text extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}