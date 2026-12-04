// Write CSS file defining .footer-links { display: flex; gap: 15px; }, link, and save HTML.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);

            // Create CSS file
            string cssPath = Path.Combine(outputDir, "styles.css");
            string cssContent = ".footer-links { display: flex; gap: 15px; }";
            File.WriteAllText(cssPath, cssContent);

            // Create HTML document with inline content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div class=\"footer-links\"><a href=\"#\">Link1</a><a href=\"#\">Link2</a></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create <link> element referencing the CSS file
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "styles.css");

            // Insert the link element into <head>
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head").First();
            head.AppendChild(link);

            // Save the HTML document
            string htmlPath = Path.Combine(outputDir, "index.html");
            document.Save(htmlPath);

            Console.WriteLine("HTML and CSS files have been created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}