// Load an HTML document, normalize whitespace in text nodes, and save the cleaned markup.

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>   This   is   a   test. </p><div>   Another   line   </div></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create an iterator for all text nodes
            var iterator = document.CreateNodeIterator(
                document.DocumentElement,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT);

            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                if (node.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                {
                    var textNode = (Aspose.Html.Dom.Text)node;
                    // Normalize whitespace: collapse multiple spaces and trim
                    string normalized = Regex.Replace(textNode.Data, @"\s+", " ").Trim();
                    textNode.Data = normalized;
                }
            }

            // Save the cleaned HTML markup
            string outputPath = "cleaned.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}