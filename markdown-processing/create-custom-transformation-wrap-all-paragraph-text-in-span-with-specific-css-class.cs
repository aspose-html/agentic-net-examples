// Create a custom transformation that wraps all paragraph text in a span with a specific CSS class.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>Hello world</p><p>Another paragraph</p></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <p> elements
            Aspose.Html.Collections.NodeList paragraphs = document.QuerySelectorAll("p");

            // Wrap each paragraph's inner HTML with a <span class="highlight">
            foreach (Aspose.Html.HTMLElement paragraph in paragraphs)
            {
                string originalInner = paragraph.InnerHTML;
                string wrappedInner = $"<span class=\"highlight\">{originalInner}</span>";
                paragraph.InnerHTML = wrappedInner;
            }

            // Save the transformed document
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine($"Transformed HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}