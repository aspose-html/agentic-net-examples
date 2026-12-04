// Load an HTML file, apply supplied per-image alt text to images, then generate a text file of filenames and alt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputHtmlPath = "sample.html";
            string outputHtmlPath = "output.html";
            string outputTextPath = "image_alts.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"">
    <img src=""image2.jpg"" alt="""">
    <img src=""image3.gif"">
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Mapping of image filenames to desired alt texts
            var altTexts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First image description" },
                { "image2.jpg", "Second image description" },
                { "image3.gif", "Third image description" }
            };

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputHtmlPath);

            // Get all <img> elements
            HTMLCollection images = document.GetElementsByTagName("img");

            // Apply alt text where missing or empty
            foreach (Element node in images)
            {
                HTMLImageElement img = node as HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src");
                    string alt = img.GetAttribute("alt");

                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        if (altTexts.TryGetValue(src, out string newAlt))
                        {
                            img.SetAttribute("alt", newAlt);
                        }
                        else
                        {
                            img.SetAttribute("alt", "Image");
                        }
                    }
                }
            }

            // Save the modified HTML (optional)
            document.Save(outputHtmlPath);

            // Generate a text file with filenames and alt texts
            using (StreamWriter writer = new StreamWriter(outputTextPath))
            {
                foreach (Element node in images)
                {
                    HTMLImageElement img = node as HTMLImageElement;
                    if (img != null)
                    {
                        string src = img.GetAttribute("src");
                        string alt = img.GetAttribute("alt");
                        writer.WriteLine($"{src}: {alt}");
                    }
                }
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}