// Load an HTML file, add a new <section> element with inline color #708090, append to body, and save.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content.</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)System.Linq.Enumerable.First(document.GetElementsByTagName("body"));

            // Create a new <section> element
            Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)document.CreateElement("section");
            // Set inline background color
            section.Style.BackgroundColor = "#708090";

            // Append the new section to the body
            body.AppendChild(section);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"HTML file processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}