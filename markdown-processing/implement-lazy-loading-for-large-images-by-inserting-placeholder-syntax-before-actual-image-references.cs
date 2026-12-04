// Implement lazy loading for large images by inserting placeholder syntax before actual image references.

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
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Image Lazy Loading Example</h1>
<img src=""https://example.com/large-image.jpg"" alt=""Large Image"" />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get all <img> elements
                HTMLCollection images = document.GetElementsByTagName("img");

                // Placeholder 1x1 transparent GIF (base64)
                const string placeholderSrc = "data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///ywAAAAAAQABAAACAUwAOw==";

                for (int i = 0; i < images.Length; i++)
                {
                    Element imageElement = (Element)images[i];
                    string src = imageElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                        continue;

                    // Store original source in a data attribute
                    imageElement.SetAttribute("data-src", src);
                    // Replace src with placeholder
                    imageElement.SetAttribute("src", placeholderSrc);
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Processing completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}