// Load HTML, replace existing stylesheet link with style.css, and save updated HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"old.css\"></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find all <link> elements and replace stylesheet href with "style.css"
            HTMLCollection linkElements = document.GetElementsByTagName("link");
            foreach (Node node in linkElements)
            {
                HTMLElement link = node as HTMLElement;
                if (link != null && link.GetAttribute("rel") == "stylesheet")
                {
                    link.SetAttribute("href", "style.css");
                }
            }

            // Save the updated HTML document
            document.Save(outputPath);

            Console.WriteLine("HTML stylesheet link replaced and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}