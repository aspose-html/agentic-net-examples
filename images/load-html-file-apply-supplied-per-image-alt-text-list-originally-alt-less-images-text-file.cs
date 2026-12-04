// Load an HTML file, apply supplied per-image alt text, then list all originally alt-less images in a text file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputHtmlPath = "sample.html";
            string outputHtmlPath = "sample_modified.html";
            string reportPath = "altless_images.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Image Test</h1>
    <img src=""image1.png"">
    <img src=""image2.jpg"" alt=""Existing Alt"">
    <img src=""image3.gif"">
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Prepare supplied alt texts (keyed by image src)
            var suppliedAlts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First image description" },
                { "image3.gif", "Third image description" }
            };

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // List to store src of images that originally lacked alt
            var altLessImages = new List<string>();

            // Process each image
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        // Record original alt-less image src
                        string src = img.GetAttribute("src");
                        altLessImages.Add(src ?? string.Empty);

                        // Apply supplied alt text if available, otherwise a placeholder
                        if (!string.IsNullOrEmpty(src) && suppliedAlts.TryGetValue(src, out string newAlt))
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

            // Save the modified HTML document
            document.Save(outputHtmlPath);

            // Write the list of originally alt-less images to a text file
            File.WriteAllLines(reportPath, altLessImages);

            Console.WriteLine("Processing completed.");
            Console.WriteLine($"Modified HTML saved to: {outputHtmlPath}");
            Console.WriteLine($"Report of alt-less images saved to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}