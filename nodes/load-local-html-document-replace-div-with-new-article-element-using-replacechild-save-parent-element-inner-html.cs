// Load a local HTML document, replace a div with a newly created article element via ReplaceChild, and save the parent element's inner HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "parent_inner.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"replaceMe\">Original div content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <div> element to replace
            HTMLCollection divCollection = document.GetElementsByTagName("div");
            if (divCollection.Length == 0)
                throw new Exception("No <div> element found in the document.");

            Element divElement = divCollection[0] as Element;
            if (divElement == null)
                throw new Exception("Failed to cast the found node to Element.");

            // Get the parent of the <div>
            Node parentNode = divElement.ParentNode;
            if (parentNode == null)
                throw new Exception("The <div> element has no parent.");

            // Create a new <article> element
            Element articleElement = document.CreateElement("article") as Element;
            if (articleElement == null)
                throw new Exception("Failed to create <article> element.");

            // Set some content for the new article
            articleElement.TextContent = "New article content";

            // Replace the <div> with the new <article>
            parentNode.ReplaceChild(articleElement, divElement);

            // Retrieve the inner HTML of the parent element
            HTMLElement parentHtmlElement = parentNode as HTMLElement;
            if (parentHtmlElement == null)
                throw new Exception("Parent node is not an HTMLElement, cannot retrieve InnerHTML.");

            string innerHtml = parentHtmlElement.InnerHTML;

            // Save the inner HTML to a file
            File.WriteAllText(outputPath, innerHtml);

            Console.WriteLine("Parent element's inner HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}