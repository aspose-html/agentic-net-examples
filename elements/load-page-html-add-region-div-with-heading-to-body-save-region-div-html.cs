// Load page.html, add a region div with heading to body, and save region_div.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "region_div.html";

            // Ensure the input file exists; create a minimal HTML file if needed.
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the existing HTML document.
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.HTMLElement body = doc.Body;

            // Create a <div> element.
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)doc.CreateElement("div");

            // Create a heading element (e.g., <h2>) with text.
            Aspose.Html.HTMLHeadingElement heading = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            heading.AppendChild(doc.CreateTextNode("Region"));

            // Assemble the new region.
            div.AppendChild(heading);
            body.AppendChild(div);

            // Save the modified document.
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}