// Load a local HTML document, clone a header node shallowly, append it to the body, and write the total header count to a file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "headerCount.txt";

            // Ensure a sample HTML file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Original Header</h1><p>Sample paragraph.</p></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);
            HTMLElement body = document.Body;

            // Find the first <h1> element
            Aspose.Html.Collections.NodeList headers = document.QuerySelectorAll("h1");
            if (headers.Length == 0)
            {
                throw new InvalidOperationException("No <h1> elements found in the document.");
            }

            // Clone the first header shallowly
            Node originalHeader = headers[0];
            Node clonedHeader = originalHeader.CloneNode(false);

            // Append the cloned header to the body
            body.AppendChild(clonedHeader);

            // Count total <h1> elements after appending
            Aspose.Html.Collections.NodeList allHeaders = document.QuerySelectorAll("h1");
            int headerCount = allHeaders.Length;

            // Write the count to a file
            File.WriteAllText(outputPath, headerCount.ToString());

            Console.WriteLine($"Header count written to '{outputPath}': {headerCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}