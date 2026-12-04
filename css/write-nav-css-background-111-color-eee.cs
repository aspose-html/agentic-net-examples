// Write CSS file defining .nav { background: #111; color: #eee; }, link it, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string cssPath = "nav.css";
            string htmlPath = "index.html";

            // Write CSS content to file
            string cssContent = ".nav { background: #111; color: #eee; }";
            File.WriteAllText(cssPath, cssContent);

            // Create an HTML document with a basic structure
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <link> element to reference the CSS file
            Aspose.Html.Dom.Element link = document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);

            // Append the <link> element to the <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(link);

            // Save the HTML document
            document.Save(htmlPath);

            Console.WriteLine("CSS and HTML files have been created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}