// Write CSS file defining .card { border-radius: 8px; padding: 10px; }, link it, save HTML.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string cssPath = "style.css";
            string htmlPath = "output.html";

            // Create CSS file
            string cssContent = ".card { border-radius: 8px; padding: 10px; }";
            File.WriteAllText(cssPath, cssContent);

            // Create HTML document with inline markup
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create and link the stylesheet
            Aspose.Html.Dom.Element link = document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);
            Aspose.Html.Dom.Element head = document.QuerySelector("head");
            head.AppendChild(link);

            // Add a sample element using the .card class
            Aspose.Html.Dom.Element div = document.CreateElement("div");
            div.SetAttribute("class", "card");
            div.TextContent = "Sample card content";
            Aspose.Html.Dom.Element body = document.QuerySelector("body");
            body.AppendChild(div);

            // Save the HTML document
            document.Save(htmlPath);

            Console.WriteLine("HTML and CSS files have been created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}