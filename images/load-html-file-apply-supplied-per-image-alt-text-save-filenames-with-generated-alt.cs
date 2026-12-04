// Load an HTML file, apply supplied per-image alt text to images, then save a list of filenames receiving generated alt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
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
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Mapping of image file names to desired alt text
            var altMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "Description for image 1" },
                { "image2.jpg", "Description for image 2" },
                { "image3.gif", "Description for image 3" }
            };

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // List to store filenames that received generated alt text
            var generatedAltFiles = new List<string>();

            // Process each image element
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string src = img.GetAttribute("src");
                        if (!string.IsNullOrEmpty(src))
                        {
                            string filename = Path.GetFileName(src);
                            if (altMapping.TryGetValue(filename, out string newAlt))
                            {
                                img.SetAttribute("alt", newAlt);
                                generatedAltFiles.Add(filename);
                            }
                        }
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);

            // Output the list of filenames that received generated alt text
            Console.WriteLine("Images with generated alt attributes:");
            foreach (string file in generatedAltFiles)
            {
                Console.WriteLine(file);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}