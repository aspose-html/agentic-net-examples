// Load HTML, set inline color #333 on all anchor elements, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><a href='https://example.com'>Example Link</a></body></html>";
            // Load HTML from string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all anchor elements
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
            foreach (Aspose.Html.Dom.Node node in anchors)
            {
                var anchor = node as Aspose.Html.HTMLElement;
                if (anchor != null)
                {
                    // Set inline color to #333
                    anchor.Style.Color = "#333";
                }
            }

            // Save modified HTML to file
            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}