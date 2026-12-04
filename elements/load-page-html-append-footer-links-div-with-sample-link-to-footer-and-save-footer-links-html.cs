// Load page.html, append a footer-links div with a sample link to footer, and save footer_links.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "footer_links.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            var body = doc.Body;

            // Create <div class="footer-links">
            var div = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div.SetAttribute("class", "footer-links");

            // Create <a href="#footer">Footer</a>
            var anchor = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            anchor.SetAttribute("href", "#footer");
            anchor.AppendChild(doc.CreateTextNode("Footer"));

            // Assemble the footer links div
            div.AppendChild(anchor);
            body.AppendChild(div);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}