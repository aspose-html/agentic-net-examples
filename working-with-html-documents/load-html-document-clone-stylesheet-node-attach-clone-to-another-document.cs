// Load an HTML document, clone its stylesheet node, and attach the clone to another document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with a stylesheet
            string inputPath = "source.html";
            string outputPath = "target.html";
            string htmlContent = "<!DOCTYPE html><html><head><style>body{background:#f0f0f0;}</style></head><body><p>Hello</p></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Load source document
            Aspose.Html.HTMLDocument sourceDoc = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <style> element
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)sourceDoc.GetElementsByTagName("style")[0];

            // Clone the stylesheet node
            Aspose.Html.Dom.Node clonedStyle = styleElement.CloneNode(true);

            // Create a new empty target document
            string emptyHtml = "<!DOCTYPE html><html><head></head><body></body></html>";
            Aspose.Html.HTMLDocument targetDoc = new Aspose.Html.HTMLDocument(emptyHtml, "about:blank");

            // Append the cloned stylesheet to the target document's <head>
            Aspose.Html.HTMLElement headElement = (Aspose.Html.HTMLElement)targetDoc.GetElementsByTagName("head")[0];
            headElement.AppendChild(clonedStyle);

            // Save the target document
            targetDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}