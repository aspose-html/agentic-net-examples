// Set sandbox flags to disable both scripts and images, load a complex page, and verify content.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Create a temporary HTML file with script and image elements
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><script>var x=1;</script></head><body><div id='test'>Hello World</div><img src='https://example.com/image.png' /></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox to disable scripts and images
            Configuration config = new Configuration();
            config.Security |= Sandbox.Scripts;
            config.Security |= Sandbox.Images;

            // Load the HTML document with the sandbox configuration
            using (HTMLDocument document = new HTMLDocument(htmlPath, config))
            {
                // Verify content of a specific element
                var element = document.GetElementById("test");
                string text = element != null ? element.TextContent : null;
                Console.WriteLine(text);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}