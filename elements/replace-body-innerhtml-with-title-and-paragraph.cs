// Open page.html, replace body innerHTML with a title and paragraph, and save body_replaced.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "page.html";
            string outputPath = "body_replaced.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Original content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            var bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                var body = (Aspose.Html.HTMLElement)bodies[0];
                // Replace inner HTML with a title and paragraph
                body.InnerHTML = "<h1>New Title</h1><p>This is a new paragraph.</p>";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}