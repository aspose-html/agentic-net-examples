// Load page.html, replace outerHTML of first h1 with an h2 heading, and save heading_replaced.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "heading_replaced.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Original Heading</h1><p>Sample paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <h1> element
            Aspose.Html.Collections.HTMLCollection h1Collection = document.GetElementsByTagName("h1");
            if (h1Collection.Length > 0)
            {
                Aspose.Html.HTMLElement firstH1 = (Aspose.Html.HTMLElement)h1Collection[0];
                // Replace its outer HTML with an <h2> heading
                firstH1.OuterHTML = "<h2>Replaced Heading</h2>";
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}