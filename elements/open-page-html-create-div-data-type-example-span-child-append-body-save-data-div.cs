// Open page.html, create a div with data-type='example' and a span child, append to body, and save data_div.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "data_div.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            var body = document.Body;

            // Create a <div> element with data-type='example'
            var div = (Aspose.Html.HTMLElement)document.CreateElement("div");
            div.SetAttribute("data-type", "example");

            // Create a <span> child element
            var span = (Aspose.Html.HTMLElement)document.CreateElement("span");

            // Build the hierarchy
            div.AppendChild(span);
            body.AppendChild(div);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}