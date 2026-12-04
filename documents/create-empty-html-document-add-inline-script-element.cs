// Create an empty HTMLDocument, add an inline script element, and save as script.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "script.html";
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement script = (Aspose.Html.HTMLElement)doc.CreateElement("script");
            script.TextContent = "console.log('Hello');";
            doc.Body.AppendChild(script);
            doc.Save(outputPath);
            Console.WriteLine($"HTML document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}