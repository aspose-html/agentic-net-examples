// Extract the Open Graph title property from a page using XPath and store it in a CSV file.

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
            // Sample HTML containing Open Graph title
            string htmlContent = "<html><head><meta property='og:title' content='Sample Title'></head><body></body></html>";
            // Load HTML from string (inline content)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to get the og:title content attribute as a string
            IXPathResult xpathResult = document.Evaluate(
                "string(//meta[@property='og:title']/@content)",
                document,
                null,
                XPathResultType.String,
                null);

            string ogTitle = xpathResult.StringValue;

            // Write the result to a CSV file
            string csvPath = "output.csv";
            using (var writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("Title");
                writer.WriteLine($"\"{ogTitle}\"");
            }

            Console.WriteLine($"Open Graph title extracted and saved to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}