// Disable image loading in sandbox, load an HTML document containing images, and confirm images are omitted.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with an image
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><body><h1>Test</h1><img src=\"https://example.com/image.png\" alt=\"Sample Image\" /></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox to disallow images (do not set Images flag)
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            // Allow scripts only as an example; images remain disabled
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the sandbox configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Retrieve all <img> elements
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                Console.WriteLine($"Number of <img> elements loaded: {images.Length}");

                // Confirm that images are omitted (expected count is 0)
                if (images.Length == 0)
                {
                    Console.WriteLine("Image loading is disabled; no images were loaded.");
                }
                else
                {
                    Console.WriteLine("Images are present in the DOM.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}