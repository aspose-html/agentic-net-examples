// Load HTML, add internal CSS setting navigation background color, then save document.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav>Navigation</nav><p>Hello World</p></body></html>";
            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create internal CSS to set navigation background color
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            styleElement.TextContent = "nav { background-color: rgb(229, 243, 253); }";

            // Append the style element to the head
            Aspose.Html.Dom.Element headElement = (Aspose.Html.Dom.Element)document.QuerySelector("head");
            if (headElement != null)
            {
                headElement.AppendChild(styleElement);
            }

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}