// Load HTML, add inline color #0066cc to all anchor elements, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><a href='https://example.com'>Example Link</a></body></html>";

            // Load HTML from string (use two-argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all anchor elements
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");

            // Apply inline color to each anchor
            for (int i = 0; i < anchors.Length; i++)
            {
                Aspose.Html.HTMLElement anchor = (Aspose.Html.HTMLElement)anchors[i];
                anchor.Style.Color = "#0066cc";
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}