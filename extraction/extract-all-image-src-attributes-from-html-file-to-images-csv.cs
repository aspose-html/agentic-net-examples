// Extract all image src attributes from an HTML file and write them to images.csv.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Example</h1>
    <img src=""images/photo1.jpg"" alt=""Photo 1"" />
    <p>Some text here.</p>
    <img src=""https://example.com/assets/logo.png"" />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Output CSV file path
            string outputPath = "images.csv";

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (Aspose.Html.Dom.Element image in images)
                {
                    string src = image.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Write the src value as a CSV line
                    writer.WriteLine(src);
                }
            }

            Console.WriteLine($"Image sources have been extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}