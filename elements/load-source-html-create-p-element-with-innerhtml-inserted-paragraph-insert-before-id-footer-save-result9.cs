// Load source.html, create a new 'p' element with InnerHTML 'Inserted paragraph.', insert before element with ID 'footer', and save as result9.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "source.html";
            string outputPath = "result9.html";

            // Ensure the source file exists; create a minimal sample if it does not
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"content\">Hello World</div><div id=\"footer\">Footer</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a new <p> element
            Aspose.Html.Dom.Element pElement = document.CreateElement("p");
            Aspose.Html.HTMLElement pHtmlElement = (Aspose.Html.HTMLElement)pElement;
            pHtmlElement.InnerHTML = "Inserted paragraph.";

            // Find the element with ID 'footer'
            Aspose.Html.Dom.Element footerElement = document.GetElementById("footer");
            if (footerElement != null && footerElement.ParentNode != null)
            {
                // Insert the new paragraph before the footer element
                footerElement.ParentNode.InsertBefore(pHtmlElement, footerElement);
            }
            else
            {
                Console.WriteLine("Element with ID 'footer' not found. Inserting at the end of body.");
                Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.Body;
                body.AppendChild(pHtmlElement);
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}