// Load a local HTML document, create a custom data attribute, set its value, attach to a span, and export the span's outer HTML.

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
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><span>Hello</span></body></html>");
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <span> element
            HTMLCollection spans = document.GetElementsByTagName("span");
            if (spans.Length > 0)
            {
                Node spanNode = spans[0];
                HTMLElement spanElement = spanNode as HTMLElement;
                if (spanElement != null)
                {
                    // Create a custom data attribute and set its value
                    spanElement.SetAttribute("data-custom", "myValue");

                    // Export the span's outer HTML
                    Console.WriteLine(spanElement.OuterHTML);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}