// Load an HTML page, disable image loading via sandbox, and confirm no images appear in output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with an image
            string htmlPath = "sample.html";
            string htmlContent = "<html><body><h1>Sample Page</h1><img src='https://example.com/image.png' alt='Sample Image'></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox to allow scripts only (images disabled)
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security = Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the sandbox configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Verify that no <img> elements are present
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                Console.WriteLine($"Number of images after sandbox restriction: {images.Length}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}