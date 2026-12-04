// Load an HTML file, apply supplied per-image alt text to images, then save the document to a given output directory.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output directory
            string htmlPath = "input.html";
            string outputDir = "output";
            string outputPath = Path.Combine(outputDir, "output.html");

            // Ensure sample input file exists
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image1.png\"><img src=\"image2.jpg\" alt=\"Existing Alt\"></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Ensure output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all image elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over each image element
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string autoAlt = "Image";
                        img.SetAttribute("alt", autoAlt);
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}