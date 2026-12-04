// Extract all image src attributes, list them in images.txt, and keep the original HTML unchanged.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <h1>Images</h1>
                        <img src=""images/photo1.jpg"" alt=""Photo 1"" />
                        <p>Some text here.</p>
                        <img src=""https://example.com/assets/logo.png"" alt=""Logo"" />
                        <img src=""/assets/icon.svg"" />
                    </body>
                </html>";

            // Load HTML document from inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all <img> elements
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                List<string> srcList = new List<string>();

                foreach (Aspose.Html.Dom.Element img in images)
                {
                    string src = img.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src))
                    {
                        srcList.Add(src);
                    }
                }

                // Write the src attributes to images.txt
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "images.txt");
                File.WriteAllLines(outputPath, srcList);
                Console.WriteLine($"Extracted {srcList.Count} image src attribute(s) to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}