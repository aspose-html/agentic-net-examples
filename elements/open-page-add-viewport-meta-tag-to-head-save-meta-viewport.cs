// Open page.html, add a viewport meta tag to head, and save meta_viewport.html.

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
            string inputPath = "page.html";
            string outputPath = "meta_viewport.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get the <head> element
                HTMLCollection heads = document.GetElementsByTagName("head");
                if (heads.Length > 0)
                {
                    HTMLElement head = (HTMLElement)heads[0];

                    // Create the viewport meta tag
                    HTMLElement meta = (HTMLElement)document.CreateElement("meta");
                    meta.SetAttribute("name", "viewport");
                    meta.SetAttribute("content", "width=device-width, initial-scale=1.0");

                    // Append the meta tag to the head
                    head.AppendChild(meta);
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Meta viewport tag added and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}