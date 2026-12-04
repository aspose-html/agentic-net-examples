// Extract alt attributes from all <img> elements using document.GetElementsByTagName('img') and GetAttribute('alt'), and save to image_alts.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with <img> elements
            string htmlContent = @"
                <html>
                    <body>
                        <img src='image1.png' alt='First image' />
                        <img src='image2.jpg' />
                        <img src='image3.gif' alt='Third image' />
                    </body>
                </html>";

            // Load the HTML document from the string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <img> elements
            HTMLCollection images = document.GetElementsByTagName("img");

            // Collect alt attributes
            List<string> altTexts = new List<string>();
            foreach (Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        alt = "(no alt)";
                    }
                    altTexts.Add(alt);
                }
            }

            // Save alt texts to a file
            string outputPath = "image_alts.txt";
            File.WriteAllLines(outputPath, altTexts);
            Console.WriteLine($"Alt attributes extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}