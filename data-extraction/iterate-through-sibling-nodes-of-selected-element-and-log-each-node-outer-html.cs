// Iterate through sibling nodes of a selected element and log each node's outer HTML.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<div><p>First</p><span>Second</span><!-- comment --><p>Third</p></div>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Select the first element inside the body (the <div>)
                Aspose.Html.Dom.Node currentNode = document.Body.FirstChild;
                Aspose.Html.HTMLElement currentElement = currentNode as Aspose.Html.HTMLElement;
                if (currentElement == null)
                {
                    Console.WriteLine("No element found.");
                    return;
                }

                // Iterate through sibling nodes of the selected element
                Aspose.Html.Dom.Node sibling = currentElement.NextSibling;
                while (sibling != null)
                {
                    Aspose.Html.HTMLElement element = sibling as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        Console.WriteLine(element.OuterHTML);
                    }
                    else if (sibling.NodeName == "#comment")
                    {
                        // Output comment node as markup
                        Console.WriteLine("<!--" + sibling.TextContent + "-->");
                    }
                    else
                    {
                        // Fallback for other node types
                        Console.WriteLine(sibling.NodeName);
                    }

                    sibling = sibling.NextSibling;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}