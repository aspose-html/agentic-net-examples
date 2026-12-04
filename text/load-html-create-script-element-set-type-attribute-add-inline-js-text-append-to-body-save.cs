// Load HTML, create a script element, set type attribute, add inline JavaScript text, append to body, and save.

using System;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Sample</p></body></html>";
            string baseUri = "about:blank";
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, baseUri);

            // Create script element
            Aspose.Html.HTMLElement script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.SetAttribute("type", "text/javascript");
            script.InnerHTML = "alert('Hello from script');";

            // Get body element
            var bodyCollection = ((Aspose.Html.Dom.Document)document).GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Append script to body
            body.AppendChild(script);

            // Save modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}