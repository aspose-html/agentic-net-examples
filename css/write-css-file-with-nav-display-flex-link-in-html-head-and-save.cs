// Write CSS file with .nav { display: flex; }, link in HTML head, and save.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define CSS content and file path
            string cssContent = ".nav { display: flex; }";
            string cssPath = "styles.css";

            // Write CSS file
            File.WriteAllText(cssPath, cssContent);

            // Define minimal HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";

            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <head> element
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];

            // Create <link> element for the stylesheet
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);

            // Append the link to the head
            head.AppendChild(link);

            // Save the HTML document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("CSS file and HTML document have been created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}