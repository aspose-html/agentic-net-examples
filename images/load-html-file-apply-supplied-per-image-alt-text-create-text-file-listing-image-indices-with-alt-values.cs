// Load an HTML file, apply supplied per-image alt text, then create a text file listing image indices with alt values.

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
            string inputPath = "input.html";
            string outputPath = "image_alts.txt";

            // Ensure a sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src='image1.png'>
    <img src='image2.jpg' alt='Existing Alt'>
    <img src='image3.gif'>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Prepare list for output lines
            List<string> lines = new List<string>();
            int index = 0;

            // Iterate over images, set missing alt attributes, collect info
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string autoAlt = $"Image {index}";
                        img.SetAttribute("alt", autoAlt);
                        alt = autoAlt;
                    }

                    lines.Add($"Image {index}: alt=\"{alt}\"");
                    index++;
                }
            }

            // Save the modified HTML back to the same file (optional)
            document.Save(inputPath);

            // Write the image alt information to a text file
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Processed {index} images. Alt texts saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}