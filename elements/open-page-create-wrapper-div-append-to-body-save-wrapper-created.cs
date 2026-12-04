// Open page.html, create a div id 'wrapper' with innerHTML '<p>Wrapper content</p>', append to body, and save wrapper_created.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "page.html");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "wrapper_created.html");

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Create <div id="wrapper"> with inner HTML
            var wrapperDiv = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            wrapperDiv.SetAttribute("id", "wrapper");
            wrapperDiv.InnerHTML = "<p>Wrapper content</p>";

            // Append the div to the body
            doc.Body.AppendChild(wrapperDiv);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}