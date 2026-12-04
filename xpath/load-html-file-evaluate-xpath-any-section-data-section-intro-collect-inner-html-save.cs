// Load an HTML file, evaluate XPathResultType.Any expression "//section[@data-section='intro']" XPath, collect inner HTML, and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<section data-section='intro'><p>Hello World</p></section>" +
                                    "<section data-section='other'><p>Other Content</p></section>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Evaluate XPath to select sections with data-section='intro'
            IXPathResult result = document.Evaluate(
                "//section[@data-section='intro']",
                document,
                null,
                XPathResultType.Any,
                null);

            // Collect inner HTML of matched nodes
            StringBuilder sb = new StringBuilder();
            for (Node node; (node = result.IterateNext()) != null;)
            {
                HTMLElement element = node as HTMLElement;
                if (element != null)
                {
                    sb.AppendLine(element.InnerHTML);
                }
            }

            // Save the collected inner HTML to an output file
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Extraction completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}