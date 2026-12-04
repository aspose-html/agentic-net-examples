// Load an HTML file, apply supplied per-image alt text to images, then save the document with a "_updated" suffix.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = Path.GetFileNameWithoutExtension(inputPath) + "_updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Images</h1>
    <img src=""image1.png"">
    <img src=""image2.jpg"" alt=""Existing alt"">
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Mapping of image src to desired alt text
            var altMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First image description" },
                { "image2.jpg", "Second image description" }
            };

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all <img> elements
            HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over each image element and set alt attribute if mapping exists
            foreach (Element node in images)
            {
                HTMLImageElement img = node as HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src");
                    if (src != null && altMap.TryGetValue(src, out string newAlt))
                    {
                        img.SetAttribute("alt", newAlt);
                    }
                }
            }

            // Save the updated document with a "_updated" suffix
            document.Save(outputPath);

            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}