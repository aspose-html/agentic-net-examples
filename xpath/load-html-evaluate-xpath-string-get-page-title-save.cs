// Load an HTML file, evaluate XPathResultType.String expression "string(//title)" to get page title, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample Title</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to get the title string
            string xpath = "string(//title)";
            var xpathResult = document.Evaluate(xpath, null, null, Aspose.Html.Dom.XPath.XPathResultType.String, null);
            string pageTitle = xpathResult.StringValue;

            // Set the document title (optional)
            document.Title = pageTitle;

            // Save the document
            document.Save(outputPath);

            Console.WriteLine($"Page title: {pageTitle}");
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}