// Apply internal CSS to all paragraph elements to set a uniform text color across the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><head></head><body><p>Hello World</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var style = document.CreateElement("style");
            style.TextContent = "p { color: blue; }";

            var head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}