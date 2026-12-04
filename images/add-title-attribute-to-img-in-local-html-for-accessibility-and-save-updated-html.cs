// In supplied local HTML, use SetAttribute to add a title attribute to an <img> element for additional accessibility information and save the updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><img src=\"image.png\" alt=\"example\" /></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Add a title attribute to each image for accessibility
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    img.SetAttribute("title", "Sample image");
                }
            }

            // Save the updated HTML document
            document.Save(outputPath);
            Console.WriteLine($"Updated HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}