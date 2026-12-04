// Load an HTML file, apply supplied per-image alt text to images, then create a text file summarizing image alt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputHtmlPath = "sample_modified.html";
            string summaryPath = "image_summary.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Images</h1>
    <img src=""image1.png"">
    <img src=""image2.jpg"" alt=""Existing Alt Text"">
    <img src=""image3.gif"">
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            var summaryLines = new List<string>();

            // Process each image
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src") ?? string.Empty;
                    string alt = img.GetAttribute("alt");

                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string autoAlt = "AutoAlt";
                        img.SetAttribute("alt", autoAlt);
                        alt = autoAlt;
                    }

                    summaryLines.Add($"src: {src}, alt: {alt}");
                }
            }

            // Save the modified HTML
            document.Save(outputHtmlPath);

            // Write the summary text file
            File.WriteAllLines(summaryPath, summaryLines);

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Modified HTML saved to: {outputHtmlPath}");
            Console.WriteLine($"Image summary saved to: {summaryPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}