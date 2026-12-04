// Set a sequential data-index attribute on each img element and save updated HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                    <body>
                        <img src='image1.png' />
                        <p>Some text</p>
                        <img src='image2.jpg' />
                        <img src='image3.gif' />
                    </body>
                </html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <img> elements
            HTMLCollection images = document.GetElementsByTagName("img");

            // Set sequential data-index attribute
            for (int i = 0; i < images.Length; i++)
            {
                var element = (Element)images[i];
                element.SetAttribute("data-index", i.ToString());
            }

            // Prepare output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save updated HTML
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}