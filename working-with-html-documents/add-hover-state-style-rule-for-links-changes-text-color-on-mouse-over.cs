// Add a hover state style rule for links that changes text color when the mouse is over.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head></head><body><a href='https://example.com'>Example Link</a></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var style = document.CreateElement("style");
            style.TextContent = "a:hover { color: red; }";

            var headCollection = document.GetElementsByTagName("head");
            var head = (Aspose.Html.HTMLElement)headCollection[0];
            head.AppendChild(style);

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}