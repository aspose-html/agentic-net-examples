// Create a new HTML document, import an external CSS file, and export the combined result as HTML.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Create a minimal external CSS file
            string cssFilePath = "style.css";
            if (!File.Exists(cssFilePath))
            {
                File.WriteAllText(cssFilePath, "body { background-color: #f0f0f0; } h1 { color: blue; }");
            }

            // Create a new HTML document from inline content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><h1>Hello, Aspose!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <link> element that references the external CSS file
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssFilePath);

            // Append the <link> element to the <head> section
            var headCollection = document.GetElementsByTagName("head");
            var head = (Aspose.Html.HTMLElement)headCollection[0];
            head.AppendChild(link);

            // Export the combined result as HTML
            string outputPath = "combined.html";
            document.Save(outputPath);
            Console.WriteLine($"Combined HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}