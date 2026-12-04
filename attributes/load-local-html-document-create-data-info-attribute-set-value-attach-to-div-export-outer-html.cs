// Load a local HTML document, create a data attribute using CreateAttribute('data-info'), set its value, attach to a div, and export the div's outer HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><div id=\"target\">Original Content</div></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the local HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Find the first <div> element
                HTMLCollection divs = document.GetElementsByTagName("div");
                if (divs.Length == 0)
                {
                    Console.WriteLine("No <div> elements found in the document.");
                    return;
                }

                Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)divs[0];

                // Create a data attribute, set its value, and attach it to the div
                Aspose.Html.Dom.Attr dataAttr = document.CreateAttribute("data-info");
                dataAttr.Value = "SampleInfo";
                div.SetAttributeNode(dataAttr);

                // Export the div's outer HTML
                string outerHtml = div.OuterHTML;
                Console.WriteLine("Div with new attribute:");
                Console.WriteLine(outerHtml);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}