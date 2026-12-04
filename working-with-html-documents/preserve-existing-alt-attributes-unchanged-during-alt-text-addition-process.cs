// Preserve existing alt attributes unchanged during the alt text addition process.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with images, some missing alt attributes
            string htmlContent = "<html><body>" +
                                 "<img src='image1.png'>" +
                                 "<img src='image2.png' alt='Existing description'>" +
                                 "<img src='image3.png' alt='   '>" +
                                 "</body></html>";

            // Load the HTML document from the string (base URI is not needed for this example)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over each image element
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    // Preserve existing alt text; add default if missing or whitespace
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        img.SetAttribute("alt", "Image");
                    }
                }
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}