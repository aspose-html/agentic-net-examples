// Apply a custom CSS class to all code block nodes by modifying their syntax properties.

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
            // Sample HTML content with code blocks
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                 "<p>Here is some code:</p>" +
                                 "<pre><code>int a = 10;</code></pre>" +
                                 "<code>Console.WriteLine(\"Hello\");</code>" +
                                 "</body></html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <code> elements
            Aspose.Html.Collections.NodeList codeElements = document.QuerySelectorAll("code");

            // Apply custom CSS class to each code element
            foreach (Aspose.Html.HTMLElement element in codeElements)
            {
                element.SetAttribute("class", "custom-code");
            }

            // Save the modified document to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ModifiedDocument.html");
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}