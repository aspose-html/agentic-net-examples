// Load a local HTML document, replace a span with a newly created strong element via ReplaceChild, and save the parent element's inner HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "parent_inner.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id='container'><p>Before <span id='target'>replace me</span> after.</p></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <span> element
            var spanNodeList = document.QuerySelectorAll("span");
            if (spanNodeList.Length == 0)
                throw new InvalidOperationException("No <span> element found in the document.");

            var span = (Aspose.Html.HTMLElement)spanNodeList[0];

            // Get the parent element of the <span>
            var parentNode = span.ParentNode;
            var parentElement = (Aspose.Html.HTMLElement)parentNode;

            // Create a new <strong> element and copy the span's inner HTML
            var strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
            strong.InnerHTML = span.InnerHTML;

            // Replace the <span> with the new <strong> element
            parentNode.ReplaceChild(strong, span);

            // Retrieve the parent element's inner HTML after replacement
            string parentInnerHtml = parentElement.InnerHTML;

            // Save the inner HTML to an output file
            File.WriteAllText(outputPath, parentInnerHtml);

            Console.WriteLine("Replacement completed. Parent inner HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}