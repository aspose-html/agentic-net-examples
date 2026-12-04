// Set static attribute values for multiple elements in the template and save HTML file.

using System;
using System.IO;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML content (template)
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p id='para1'>Paragraph</p><a href='https://example.com'>Link</a></body></html>";

            // Load the HTML content into a document (base URI is a placeholder)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set static attribute for the <p> element
            HTMLCollection pElements = document.GetElementsByTagName("p");
            if (pElements.Length > 0)
            {
                Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)pElements[0];
                paragraph.SetAttribute("style", "color:red; font-weight:bold;");
            }

            // Set static attribute for the <a> element
            HTMLCollection aElements = document.GetElementsByTagName("a");
            if (aElements.Length > 0)
            {
                Aspose.Html.HTMLElement anchor = (Aspose.Html.HTMLElement)aElements[0];
                anchor.SetAttribute("target", "_blank");
                anchor.SetAttribute("rel", "noopener");
            }

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("HTML file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}