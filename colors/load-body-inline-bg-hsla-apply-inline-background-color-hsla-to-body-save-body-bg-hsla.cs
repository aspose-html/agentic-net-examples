// Load body_inline_bg_hsla.html, apply inline background-color hsla(0,0%,98%,0.95) to <body>, save body_bg_hsla.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "body_inline_bg_hsla.html";
            string outputPath = "body_bg_hsla.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            var bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                var body = (Aspose.Html.HTMLElement)bodies[0];
                // Apply inline background-color using HSLA
                body.SetAttribute("style", "background-color: hsla(0,0%,98%,0.95);");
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