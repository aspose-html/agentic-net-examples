// Load a local HTML document, replace an existing image node with a newly created img element via ReplaceChild, and record the replaced node's src attribute.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "modified.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img id=\"oldImg\" src=\"old.png\" alt=\"old image\"/></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get all <img> elements
                HTMLCollection images = document.GetElementsByTagName("img");
                if (images.Length == 0)
                {
                    Console.WriteLine("No <img> elements found in the document.");
                    return;
                }

                // Replace the first <img> element
                Element oldImg = (Element)images[0];
                string oldSrc = oldImg.GetAttribute("src");
                Console.WriteLine($"Replaced image src: {oldSrc}");

                // Create a new <img> element
                Element newImg = document.CreateElement("img");
                newImg.SetAttribute("src", "new.png");
                newImg.SetAttribute("alt", "new image");

                // Perform the replacement
                Node parent = oldImg.ParentNode;
                parent.ReplaceChild(newImg, oldImg);

                // Save the modified document
                document.Save(outputPath);
                Console.WriteLine($"Modified document saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}