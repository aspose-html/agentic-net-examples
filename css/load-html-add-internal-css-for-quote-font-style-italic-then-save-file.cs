// Load HTML, add internal CSS for .quote { font-style: italic; }, then save file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p class=\"quote\">Hello World</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
                throw new Exception("Head element not found.");

            var head = (Aspose.Html.HTMLElement)headCollection[0];
            var style = document.CreateElement("style");
            style.TextContent = ".quote { font-style: italic; }";
            head.AppendChild(style);

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}