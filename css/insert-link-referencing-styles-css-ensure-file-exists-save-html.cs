// Insert a link element referencing styles.css, ensure file exists, and save HTML.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string outputHtmlPath = "output.html";
            string cssFilePath = "styles.css";

            // Ensure the CSS file exists
            if (!File.Exists(cssFilePath))
            {
                File.WriteAllText(cssFilePath, "body { font-family: Arial, sans-serif; }");
            }

            // Create a minimal HTML document
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <link> element referencing the CSS file
            Aspose.Html.Dom.Element linkElement = document.CreateElement("link");
            linkElement.SetAttribute("rel", "stylesheet");
            linkElement.SetAttribute("href", "styles.css");

            // Append the <link> element to the <head>
            Aspose.Html.Dom.Element headElement = document.QuerySelector("head");
            if (headElement != null)
            {
                headElement.AppendChild(linkElement);
            }

            // Save the modified HTML document
            document.Save(outputHtmlPath);

            Console.WriteLine("HTML document saved to: " + Path.GetFullPath(outputHtmlPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}