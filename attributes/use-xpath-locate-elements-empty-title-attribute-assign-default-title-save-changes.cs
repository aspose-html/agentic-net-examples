// Use XPath to locate elements with empty title attribute, assign default title, and save changes.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                                    "<a href=\"#\" title=\"\">Link1</a>" +
                                    "<div title=\"\">Div1</div>" +
                                    "<span title=\"Existing\">Span</span>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // XPath to select elements with an empty title attribute
            string xpath = "//*[@title='']";

            // Evaluate the XPath expression
            IXPathResult result = document.Evaluate(
                xpath,
                document,
                null,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over matched nodes and set a default title
            Node node = result.IterateNext();
            while (node != null)
            {
                // Cast to Element to modify attributes
                Element element = node as Element;
                if (element != null)
                {
                    element.SetAttribute("title", "Default Title");
                }

                node = result.IterateNext();
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Processing completed. Modified file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}