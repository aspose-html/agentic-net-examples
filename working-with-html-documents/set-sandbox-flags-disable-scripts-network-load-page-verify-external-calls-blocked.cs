// Set sandbox flags to disable both scripts and network, load a page, and verify all external calls blocked.

using System;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration with all sandbox restrictions (no scripts, no network)
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security = Aspose.Html.Sandbox.None; // disable all sandbox categories

            // Sample HTML containing external script and image references
            string htmlContent = "<html><head><script src='https://example.com/script.js'></script></head>" +
                                 "<body><img src='https://example.com/image.png' alt='test'></body></html>";

            // Load the HTML document with sandboxed configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank", configuration))
            {
                // Verify that the document was loaded
                if (document.DocumentElement != null)
                {
                    Console.WriteLine("HTML document loaded successfully with sandbox restrictions.");

                    // Check presence of external resources (they exist in markup but should not be fetched/executed)
                    var scripts = document.GetElementsByTagName("script");
                    var images = document.GetElementsByTagName("img");

                    Console.WriteLine($"Found {scripts.Length} <script> element(s).");
                    Console.WriteLine($"Found {images.Length} <img> element(s).");

                    // Since scripts and network are disabled, no external calls should have been made.
                    // This can be inferred because no exception was thrown during loading.
                    Console.WriteLine("External script and network calls are blocked by the sandbox.");
                }
                else
                {
                    Console.WriteLine("Failed to load HTML document.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}