// Configure sandbox to allow images, disable scripts, load a page, and verify only images appear.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with an image and a script
            string htmlContent = "<html><head><script>console.log('script executed');</script></head><body><img src='https://example.com/image.png' alt='sample'></body></html>";
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox: allow images, scripts are not allowed (default)
            Configuration configuration = new Configuration();
            configuration.Security |= Sandbox.Images;

            // Load the HTML document with the sandbox configuration
            HTMLDocument document = new HTMLDocument(htmlPath, configuration);

            // Verify that script elements are not present (sandbox disabled scripts)
            HTMLCollection scriptElements = document.GetElementsByTagName("script");
            Console.WriteLine($"Script elements count: {scriptElements.Length}");

            // Verify that image elements are present
            HTMLCollection imageElements = document.GetElementsByTagName("img");
            Console.WriteLine($"Image elements count: {imageElements.Length}");

            for (int i = 0; i < imageElements.Length; i++)
            {
                HTMLImageElement img = imageElements[i] as HTMLImageElement;
                string src = img != null ? img.GetAttribute("src") : "N/A";
                Console.WriteLine($"Image {i} src: {src}");
            }

            // Clean up temporary file
            if (File.Exists(htmlPath))
            {
                File.Delete(htmlPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}