// Detect and remove empty elements that contain no child nodes or text content.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<div id='empty1'></div>
<p>   </p>
<span>Non-empty</span>
<section>
    <div></div>
    <p>Text</p>
</section>
</body>
</html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Remove empty elements recursively
            RemoveEmptyElements(document.DocumentElement);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void RemoveEmptyElements(Aspose.Html.Dom.Node node)
    {
        var child = node.FirstChild;
        while (child != null)
        {
            var next = child.NextSibling;

            // Process descendants first
            RemoveEmptyElements(child);

            // After processing children, check if the current child is an element and empty
            if (child is Aspose.Html.Dom.Element element)
            {
                // An element is considered empty if it has no child nodes and its text content is whitespace or empty
                bool hasNoChildren = element.FirstChild == null;
                bool textIsEmpty = string.IsNullOrWhiteSpace(element.TextContent);

                if (hasNoChildren && textIsEmpty)
                {
                    node.RemoveChild(child);
                }
            }

            child = next;
        }
    }
}