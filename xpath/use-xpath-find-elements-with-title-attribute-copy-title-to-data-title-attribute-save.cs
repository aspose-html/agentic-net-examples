// Use XPath to find elements with title attribute, copy title to data-title attribute, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div title=\"Sample\">Content</div><p title=\"Paragraph\">Text</p></body></html>";

            // Load the HTML document from the string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // XPath to select all elements that have a 'title' attribute
            var xpathResult = doc.Evaluate("//*[@title]", doc, null, Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator, null);

            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string titleValue = element.GetAttribute("title");
                    if (titleValue != null)
                    {
                        // Copy the title attribute value to a new data-title attribute
                        element.SetAttribute("data-title", titleValue);
                    }
                }
            }

            // Save the modified document
            string outputPath = "output.html";
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}