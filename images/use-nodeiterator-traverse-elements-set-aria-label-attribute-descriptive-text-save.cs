// Use NodeIterator to traverse elements, set aria-label attribute to descriptive text, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Add a sample paragraph to the body
            var body = document.Body;
            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var textNode = document.CreateTextNode("Hello World");
            paragraph.AppendChild(textNode);
            body.AppendChild(paragraph);

            // Create a NodeIterator to traverse all element nodes
            var iterator = document.CreateNodeIterator(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    // Set aria-label attribute with a descriptive text
                    element.SetAttribute("aria-label", "Descriptive text");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}