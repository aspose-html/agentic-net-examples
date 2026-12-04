// Use NodeIterator to traverse all elements, add tabindex attribute with value 0, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div><p>Hello World</p></div></body></html>";
            string baseUri = "about:blank";

            // Load the document from inline HTML
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create a NodeIterator that walks all element nodes
            var iterator = document.CreateNodeIterator(
                document.DocumentElement,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("tabindex", "0");
                }
            }

            iterator.Detach();

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}