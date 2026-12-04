// Trim leading and trailing whitespace from every text node to ensure consistent spacing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>   Hello   world!   </p><div>   Sample   <span>   Text   </span></div></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Dom.Traversal.INodeIterator iterator = document.CreateNodeIterator(document, Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT);
                Aspose.Html.Dom.Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    string trimmed = node.TextContent.Trim();
                    node.TextContent = trimmed;
                }

                string outputPath = "trimmed_output.html";
                document.Save(outputPath);
                Console.WriteLine($"Trimmed HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}