// Remove all empty list items to clean up list structures and avoid rendering issues.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with empty <li> elements
            string htmlContent = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>   </li><li></li><li>Item 2</li></ul></body></html>";

            // Load HTML from string (base URI is not needed for this example)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <li> elements
            Aspose.Html.Collections.HTMLCollection listItems = document.GetElementsByTagName("li");

            // Collect empty list items
            List<Aspose.Html.Dom.Node> nodesToRemove = new List<Aspose.Html.Dom.Node>();
            foreach (Aspose.Html.Dom.Node node in listItems)
            {
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    // Consider an <li> empty if its text content is null, empty or whitespace only
                    if (string.IsNullOrWhiteSpace(element.TextContent))
                    {
                        nodesToRemove.Add(element);
                    }
                }
            }

            // Remove the collected empty <li> elements
            foreach (Aspose.Html.Dom.Node node in nodesToRemove)
            {
                Aspose.Html.Dom.Node parent = node.ParentNode;
                if (parent != null)
                {
                    parent.RemoveChild(node);
                }
            }

            // Save the cleaned HTML to a file
            string outputPath = "cleaned.html";
            document.Save(outputPath);

            System.Console.WriteLine($"Cleaned HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}