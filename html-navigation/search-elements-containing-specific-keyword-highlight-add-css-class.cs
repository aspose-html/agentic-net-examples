// Search for elements containing a specific keyword and highlight them by adding a CSS class.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                    <head><title>Sample Document</title></head>
                    <body>
                        <p>This is a paragraph with the keyword Aspose.</p>
                        <div>Another element without the key.</div>
                        <span>Keyword appears here: Aspose.</span>
                    </body>
                </html>";

            // Keyword to search for
            string keyword = "Aspose";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("*");

            // Highlight elements containing the keyword
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                if (!string.IsNullOrEmpty(element.InnerHTML) && element.InnerHTML.Contains(keyword))
                {
                    element.Style.BackgroundColor = "yellow";
                }
            }

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}