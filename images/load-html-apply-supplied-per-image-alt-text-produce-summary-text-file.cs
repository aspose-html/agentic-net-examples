// Load an HTML file, apply supplied per-image alt text to images, then produce a text file summarizing each image's alt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<img src='image1.png'>" +
                                    "<img src='image2.jpg' alt='Existing alt'>" +
                                    "<img src='image3.gif'>" +
                                    "</body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Mapping of image src to desired alt text
            var altMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First image description" },
                { "image2.jpg", "Second image description" },
                { "image3.gif", "Third image description" }
            };

            // Collect summary lines
            var summaryLines = new List<string>();

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src") ?? string.Empty;
                    string alt = img.GetAttribute("alt");

                    // Apply supplied alt text if available
                    if (altMap.TryGetValue(src, out string suppliedAlt))
                    {
                        img.SetAttribute("alt", suppliedAlt);
                        alt = suppliedAlt;
                    }
                    else if (string.IsNullOrWhiteSpace(alt))
                    {
                        // Fallback alt text when none supplied
                        string autoAlt = "Image without description";
                        img.SetAttribute("alt", autoAlt);
                        alt = autoAlt;
                    }

                    summaryLines.Add($"src: {src}, alt: {alt}");
                }
            }

            // Save the modified HTML (optional)
            string modifiedHtmlPath = "modified.html";
            document.Save(modifiedHtmlPath);

            // Write summary to a text file
            string summaryPath = "image_alts.txt";
            File.WriteAllLines(summaryPath, summaryLines);

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Modified HTML saved to: {modifiedHtmlPath}");
            Console.WriteLine($"Image alt summary saved to: {summaryPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}