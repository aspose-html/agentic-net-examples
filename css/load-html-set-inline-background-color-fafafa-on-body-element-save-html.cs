// Load HTML, set inline background-color #fafafa on body element, then save HTML.

using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
            // Output file path
            string outputPath = "output.html";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <body> element
            var body = (Aspose.Html.HTMLElement)Enumerable.First(document.GetElementsByTagName("body"));

            // Set inline background color
            body.Style.BackgroundColor = "#fafafa";

            // Save the modified HTML
            document.Save(outputPath);

            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}