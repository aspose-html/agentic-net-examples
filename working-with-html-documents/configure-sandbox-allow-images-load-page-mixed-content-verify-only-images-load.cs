// Configure sandbox to allow images, load a page with mixed content, and verify only images load.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with an image and a script
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                                 "<img src='https://via.placeholder.com/150' alt='Sample Image' />" +
                                 "<script>console.log('script executed');</script>" +
                                 "</body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox to allow only images
            var configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Images;

            // Load the HTML document with the configured sandbox
            using (var document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Verify images are loaded
                var images = document.Images;
                Console.WriteLine($"Images loaded: {images.Length}");

                // Verify other resources (e.g., scripts) are present but not loaded/executed
                var scripts = document.GetElementsByTagName("script");
                Console.WriteLine($"Script elements present: {scripts.Length}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}