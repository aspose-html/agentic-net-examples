// Configure HTMLSaveOptions.ResourceHandlingOptions to embed the images and save as embedded_resources.html.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string imagePath = "sample.png";
            string outputPath = "embedded_resources.html";

            // Create a minimal sample image if it does not exist
            if (!File.Exists(imagePath))
            {
                using (Bitmap bmp = new Bitmap(1, 1))
                {
                    bmp.SetPixel(0, 0, Color.Black);
                    bmp.Save(imagePath);
                }
            }

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><h1>Sample</h1><img src=\"sample.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Configure HTML save options to embed resources (images, etc.)
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            saveOptions.ResourceHandlingOptions.Default = ResourceHandling.Embed;

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Save the document with embedded resources
            document.Save(outputPath, saveOptions);

            Console.WriteLine("HTML saved with embedded resources to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}