// Load HTML, set inline underline text-decoration on first anchor, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><a href=\"https://example.com\">Link</a></body></html>";
            // Base URI for the inline content
            string baseUri = "about:blank";

            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get the first <a> element
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
            if (anchors.Length > 0)
            {
                Aspose.Html.HTMLElement firstAnchor = (Aspose.Html.HTMLElement)anchors[0];
                // Set inline underline text-decoration
                firstAnchor.Style.TextDecoration = "underline";
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}