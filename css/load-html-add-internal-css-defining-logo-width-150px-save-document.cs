// Load HTML, add internal CSS defining .logo width 150px, then save document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";

            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <style> element with the desired CSS
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            styleElement.TextContent = ".logo { width: 150px; }";

            // Find the <head> element and append the style
            Aspose.Html.Dom.Element headElement = (Aspose.Html.Dom.Element)document.QuerySelector("head");
            if (headElement != null)
            {
                headElement.AppendChild(styleElement);
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}