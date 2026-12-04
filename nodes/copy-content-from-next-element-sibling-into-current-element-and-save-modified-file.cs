// Copy content from NextElementSibling element into current element and save the modified file.

using System;
using System.Text;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div id=\"a\">First</div><div id=\"b\">Second</div></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);

            using (MemoryStream inputStream = new MemoryStream(bytes))
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                // Get all <div> elements
                Aspose.Html.Collections.HTMLCollection divElements = document.GetElementsByTagName("div");

                foreach (Aspose.Html.Dom.Element element in divElements)
                {
                    // Find the next sibling node
                    Aspose.Html.Dom.Node nextNode = element.NextSibling;

                    // Ensure the next sibling is an element node
                    if (nextNode != null && nextNode.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                    {
                        Aspose.Html.HTMLElement currentElement = element as Aspose.Html.HTMLElement;
                        Aspose.Html.HTMLElement nextElement = nextNode as Aspose.Html.HTMLElement;

                        if (currentElement != null && nextElement != null)
                        {
                            // Copy inner HTML from the next sibling into the current element
                            currentElement.InnerHTML = nextElement.InnerHTML;
                        }
                    }
                }

                // Save the modified document
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine($"Modified HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}