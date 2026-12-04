// Load a local HTML file, set inline style on first paragraph, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <p> element
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length > 0)
            {
                Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)paragraphs[0];
                // Set an inline style attribute
                paragraph.SetAttribute("style", "color: red; background-color: #e1f0fe;");
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"HTML file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}