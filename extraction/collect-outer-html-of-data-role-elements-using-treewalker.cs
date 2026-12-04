// Collect outer HTML of elements with data-role attribute using TreeWalker and save to role_elements.html.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<div data-role=\"header\">Header</div>" +
                                 "<p>No role</p>" +
                                 "<span data-role=\"footer\">Footer</span>" +
                                 "</body></html>";

            // Load the HTML document from a string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a TreeWalker to traverse all element nodes
            ITreeWalker walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                null);

            var sb = new StringBuilder();

            // Walk through the nodes and collect outer HTML of elements with data-role attribute
            while (walker.NextNode() != null)
            {
                var node = walker.CurrentNode;
                var element = node as Aspose.Html.HTMLElement;
                if (element != null && element.HasAttribute("data-role"))
                {
                    sb.AppendLine(element.OuterHTML);
                }
            }

            // Save the collected outer HTML to a file
            string outputPath = "role_elements.html";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Collected outer HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}