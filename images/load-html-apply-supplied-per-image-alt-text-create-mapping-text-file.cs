// Load an HTML file, apply supplied per-image alt text, then create a text file mapping image indices to alt values.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";
            string mappingPath = "image_alts.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<img src=\"img1.png\"/>" +
                                    "<img src=\"img2.png\" alt=\"Existing alt\"/>" +
                                    "<img src=\"img3.png\"/>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Alt texts to apply (in order)
            string[] altTexts = new string[] { "First image", "Second image", "Third image" };

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            var mappingLines = new List<string>();

            for (int i = 0; i < images.Length; i++)
            {
                var node = images[i] as Aspose.Html.HTMLImageElement;
                if (node != null)
                {
                    string alt = node.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt) && i < altTexts.Length)
                    {
                        alt = altTexts[i];
                        node.SetAttribute("alt", alt);
                    }
                    else
                    {
                        alt = node.GetAttribute("alt") ?? string.Empty;
                    }

                    mappingLines.Add($"{i}: {alt}");
                }
            }

            // Save the modified HTML
            document.Save(outputPath);

            // Write the image index to alt text mapping
            File.WriteAllLines(mappingPath, mappingLines);

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}