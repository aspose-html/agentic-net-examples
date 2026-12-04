// Extract alt attributes from ".gallery img" elements using document.QuerySelectorAll('.gallery img') and GetAttribute('alt'), and save to gallery_image_alts.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a gallery of images
            string htmlContent = @"
                <html>
                    <body>
                        <div class='gallery'>
                            <img src='img1.jpg' alt='First Image' />
                            <img src='img2.jpg' alt='Second Image' />
                            <img src='img3.jpg' />
                        </div>
                    </body>
                </html>";

            // Load the HTML document from the string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all img elements inside elements with class 'gallery'
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".gallery img");

            var altTexts = new List<string>();

            for (int i = 0; i < nodeList.Length; i++)
            {
                var node = nodeList[i];
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (!string.IsNullOrWhiteSpace(alt))
                    {
                        altTexts.Add(alt);
                    }
                }
            }

            // Save the extracted alt attributes to a text file
            string outputPath = "gallery_image_alts.txt";
            File.WriteAllLines(outputPath, altTexts);

            Console.WriteLine($"Extracted {altTexts.Count} alt attribute(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}