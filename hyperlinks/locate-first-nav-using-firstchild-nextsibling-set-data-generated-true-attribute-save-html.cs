// Locate first <nav> using FirstChild/NextSibling, set data-generated="true" attribute, and save HTML.

using System;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a <nav> element
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Header</header><nav>Navigation</nav><section>Content</section></body></html>";

            // Load HTML from string using two‑argument constructor
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Traverse the DOM to find the first <nav> element
            Node current = document.Body.FirstChild;
            while (current != null)
            {
                if (current.NodeType == Node.ELEMENT_NODE)
                {
                    var element = (Element)current;
                    if (string.Equals(element.TagName, "nav", StringComparison.OrdinalIgnoreCase))
                    {
                        // Set the required attribute
                        element.SetAttribute("data-generated", "true");
                        break;
                    }
                }
                current = current.NextSibling;
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}