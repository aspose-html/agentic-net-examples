// Load HTML, replace stylesheet link with theme-dark.css and save updated HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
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
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello, World!</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find all <link> elements and replace stylesheet href
            HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                HTMLElement linkElement = links[i] as HTMLElement;
                if (linkElement != null)
                {
                    string rel = linkElement.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase))
                    {
                        linkElement.SetAttribute("href", "theme-dark.css");
                    }
                }
            }

            // Save the updated HTML document
            document.Save(outputPath);

            Console.WriteLine("HTML processed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}