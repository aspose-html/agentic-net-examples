// Load HTML, set inline font-size 14px on subtitle class element, then save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample</title></head><body><h2 class=\"subtitle\">Hello World</h2></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the first element with class 'subtitle'
            var elements = document.GetElementsByTagName("h2");
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null && element.GetAttribute("class") == "subtitle")
                {
                    // Set inline style for font-size
                    element.SetAttribute("style", "font-size:14px;");
                    break;
                }
            }

            // Save the modified HTML to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}