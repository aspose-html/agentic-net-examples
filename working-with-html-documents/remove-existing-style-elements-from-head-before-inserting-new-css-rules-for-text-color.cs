// Remove existing style elements from the head before inserting new CSS rules for text color.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an existing <style> element
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <style>
        p { font-size: 12px; }
    </style>
</head>
<body>
    <p>Hello World</p>
</body>
</html>";

            // Load the HTML document from the string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <head> element
            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
                throw new InvalidOperationException("No <head> element found.");

            var head = (Aspose.Html.HTMLElement)headCollection[0];

            // Remove all existing <style> elements from the head
            var existingStyles = head.GetElementsByTagName("style");
            for (int i = existingStyles.Length - 1; i >= 0; i--)
            {
                var styleElem = (Aspose.Html.HTMLElement)existingStyles[i];
                head.RemoveChild(styleElem);
            }

            // Create a new <style> element with CSS rules for text color
            var newStyle = (Aspose.Html.HTMLElement)document.CreateElement("style");
            newStyle.TextContent = "body { color: blue; }";

            // Append the new style element to the head
            head.AppendChild(newStyle);

            // Save the modified document to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            Console.WriteLine($"Document saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}