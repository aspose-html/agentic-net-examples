// Open page.html, prepend a meta keywords tag to head, and save meta_keywords.html.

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
            // Define input and output file paths
            string inputPath = "page.html";
            string outputPath = "meta_keywords.html";

            // Ensure the input file exists; create a minimal sample if needed
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get the <head> element
                HTMLCollection headElements = document.GetElementsByTagName("head");
                if (headElements.Length == 0)
                {
                    // If no <head>, create one and insert it before <body>
                    Element head = (Element)document.CreateElement("head");
                    Element html = (Element)document.GetElementsByTagName("html")[0];
                    Element body = (Element)document.GetElementsByTagName("body")[0];
                    html.InsertBefore(head, body);
                }

                // Re-fetch the head element after possible creation
                headElements = document.GetElementsByTagName("head");
                Element headElement = (Element)headElements[0];

                // Create the <meta name="keywords" content="..."> element
                Element meta = (Element)document.CreateElement("meta");
                meta.SetAttribute("name", "keywords");
                meta.SetAttribute("content", "example, keywords, aspnet");

                // Prepend the meta element to the head
                Node firstChild = headElement.FirstChild;
                headElement.InsertBefore(meta, firstChild);

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Meta keywords tag added and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}