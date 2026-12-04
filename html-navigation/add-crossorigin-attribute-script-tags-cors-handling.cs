// Add a crossorigin attribute to external script tags to enable CORS handling.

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
            // Sample HTML with external script
            string htmlContent = "<!DOCTYPE html><html><head><script src=\"https://example.com/script.js\"></script></head><body></body></html>";
            string tempFile = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(tempFile, htmlContent);

            // Enable script execution sandbox
            Configuration configuration = new Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Load document with configuration
            using (HTMLDocument document = new HTMLDocument(tempFile, configuration))
            {
                // Find all <script> elements
                HTMLCollection scriptElements = document.GetElementsByTagName("script");
                for (int i = 0; i < scriptElements.Length; i++)
                {
                    Element script = (Element)scriptElements[i];
                    string src = script.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src))
                    {
                        // Add crossorigin attribute to enable CORS handling
                        script.SetAttribute("crossorigin", "anonymous");
                    }
                }

                // Output modified HTML
                string output = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                Console.WriteLine(output);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}