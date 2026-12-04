// Load a local HTML document, compile an XPath that returns the document title, evaluate it, and save the title text to a file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "title.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample Title</title></head><body></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Compile and evaluate XPath to get the title text
            IXPathResult xpathResult = document.Evaluate(
                "//title/text()",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.String,
                null);

            string title = xpathResult.StringValue;

            // Save the title to a file
            File.WriteAllText(outputPath, title);

            Console.WriteLine($"Title extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}