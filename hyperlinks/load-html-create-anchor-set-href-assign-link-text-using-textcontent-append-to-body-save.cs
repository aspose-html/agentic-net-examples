// Load HTML, create an anchor element, set href attribute, assign link text via TextContent, append to body, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load minimal HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var body = doc.Body;

            var anchor = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            anchor.SetAttribute("href", "https://example.com");
            anchor.TextContent = "Example Link";

            body.AppendChild(anchor);

            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}