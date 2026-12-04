// Convert all <i> tags to <em> tags for better accessibility compliance throughout the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>This is <i>italic</i> and <i class='style'>styled</i> text.</p></body></html>";

            // Load HTML document from inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all <i> elements
                Aspose.Html.Collections.HTMLCollection iElements = document.GetElementsByTagName("i");

                // Iterate in reverse to safely replace nodes
                for (int index = iElements.Length - 1; index >= 0; index--)
                {
                    Aspose.Html.HTMLElement iElement = (Aspose.Html.HTMLElement)iElements[index];

                    // Create a new <em> element
                    Aspose.Html.HTMLElement emElement = (Aspose.Html.HTMLElement)document.CreateElement("em");

                    // Copy inner HTML (children) from <i> to <em>
                    emElement.InnerHTML = iElement.InnerHTML;

                    // Copy attributes from <i> to <em> (if any)
                    Aspose.Html.Collections.NamedNodeMap attributes = iElement.Attributes;
                    for (int attrIndex = 0; attrIndex < attributes.Length; attrIndex++)
                    {
                        Aspose.Html.Dom.Attr attr = (Aspose.Html.Dom.Attr)attributes[attrIndex];
                        emElement.SetAttribute(attr.Name, attr.Value);
                    }

                    // Replace <i> with <em> in the DOM
                    iElement.ParentNode.ReplaceChild(emElement, iElement);
                }

                // Save the modified document
                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}