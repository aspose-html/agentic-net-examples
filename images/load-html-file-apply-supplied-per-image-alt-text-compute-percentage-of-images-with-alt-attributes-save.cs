// Load an HTML file, apply supplied per-image alt text, then compute percentage of images with alt attributes, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<img src=\"image1.png\" />" +
                                    "<img src=\"image2.jpg\" alt=\"Existing alt\" />" +
                                    "<img src=\"image3.gif\" />" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Mapping of image src to desired alt text
            var altTexts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First image description" },
                { "image3.gif", "Third image description" }
            };

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            int totalImages = images.Length;
            int imagesWithAlt = 0;

            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string src = img.GetAttribute("src");
                        if (src != null && altTexts.TryGetValue(src, out string autoAlt))
                        {
                            img.SetAttribute("alt", autoAlt);
                            alt = autoAlt;
                        }
                        else
                        {
                            img.SetAttribute("alt", "Default alt");
                            alt = "Default alt";
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(alt))
                    {
                        imagesWithAlt++;
                    }
                }
            }

            double percentage = totalImages > 0 ? (double)imagesWithAlt / totalImages * 100.0 : 0.0;
            Console.WriteLine($"Images with alt attribute: {imagesWithAlt}/{totalImages} ({percentage:F2}%)");

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}