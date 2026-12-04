// Apply custom CSS that changes link colors, inject it into the HTMLDocument head, and save the updated HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><a href=\"https://example.com\">Example Link</a></body></html>";
            string outputPath = "output.html";

            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create style element with custom CSS for links
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "a { color: blue; }";

            // Get head element
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];

            // Append style to head
            head.AppendChild(style);

            // Save updated HTML
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}