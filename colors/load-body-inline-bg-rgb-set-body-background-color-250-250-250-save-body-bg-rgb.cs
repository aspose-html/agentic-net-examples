// Load body_inline_bg_rgb.html, set <body> inline background-color rgb(250,250,250), save body_bg_rgb.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "body_inline_bg_rgb.html";
            string outputPath = "body_bg_rgb.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Sample content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];
                // Remove any existing background-color inline style
                body.Style.RemoveProperty("background-color");
                // Set new inline background-color
                body.Style.SetProperty("background-color", "rgb(250,250,250)", "");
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