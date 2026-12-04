// Open page.html, replace body innerHTML with header and main markup, and save body_replaced.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "body_replaced.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length == 0)
                throw new InvalidOperationException("No <body> element found in the document.");

            var body = (Aspose.Html.HTMLElement)bodies[0];

            // Replace inner HTML of the body
            string newContent = "<header><h1>Header Section</h1></header><main><p>Main section content.</p></main>";
            body.InnerHTML = newContent;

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