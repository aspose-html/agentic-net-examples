// Load an HTML file, apply supplied per-image alt text to images, then save a text file counting images receiving alt.

using System;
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
            // Input and output file paths
            string inputPath = "sample.html";
            string outputHtmlPath = "output.html";
            string countFilePath = "image_alt_count.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src='image1.png'>
    <img src='image2.png' alt='Existing Alt'>
    <img src='image3.png'>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all <img> elements
            HTMLCollection images = document.GetElementsByTagName("img");

            // Sample per-image alt texts
            string[] altTexts = { "First image", "Second image", "Third image" };
            int altIndex = 0;
            int updatedCount = 0;

            // Iterate over images and set alt attribute where missing
            foreach (Element node in images)
            {
                HTMLImageElement img = node as HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string autoAlt = altIndex < altTexts.Length ? altTexts[altIndex] : "Default Alt";
                        img.SetAttribute("alt", autoAlt);
                        updatedCount++;
                        altIndex++;
                    }
                }
            }

            // Save the modified HTML
            document.Save(outputHtmlPath);

            // Write the count of images that received alt text to a text file
            File.WriteAllText(countFilePath, updatedCount.ToString());

            Console.WriteLine($"Processing completed. {updatedCount} image(s) updated.");
            Console.WriteLine($"Modified HTML saved to: {outputHtmlPath}");
            Console.WriteLine($"Count saved to: {countFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}