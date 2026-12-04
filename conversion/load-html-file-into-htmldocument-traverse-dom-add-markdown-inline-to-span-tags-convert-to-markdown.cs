// Load an HTML file into HTMLDocument, traverse the DOM to add markdown='inline' to span tags, then convert to Markdown.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string sourcePath = "sample.html";
            string htmlContent = "<html><body><p>Hello <span>world</span>!</p></body></html>";
            System.IO.File.WriteAllText(sourcePath, htmlContent);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Add markdown='inline' to all <span> elements
            Aspose.Html.Collections.NodeList spanNodes = document.QuerySelectorAll("span");
            foreach (Aspose.Html.Dom.Node node in spanNodes)
            {
                if (node is Aspose.Html.Dom.Element element)
                {
                    element.SetAttribute("markdown", "inline");
                }
            }

            // Convert modified HTML to Markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string markdownPath = "output.md";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, markdownPath);

            // Output results
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. Markdown saved at " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}