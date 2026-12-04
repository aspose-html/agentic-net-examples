// Create an HTML document, add a meta robots tag with noindex, and verify search engine directives.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare HTML content with meta robots noindex
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"robots\" content=\"noindex\" /></head><body><h1>Sample Page</h1></body></html>";
            string tempFile = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(tempFile, htmlContent);

            // Create configuration allowing scripts (sandbox)
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document from the temporary file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(tempFile, configuration))
            {
                // Find meta tags
                HTMLCollection metaElements = document.GetElementsByTagName("meta");
                bool found = false;
                for (int i = 0; i < metaElements.Length; i++)
                {
                    Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)metaElements[i];
                    string nameAttr = element.GetAttribute("name");
                    if (!string.IsNullOrEmpty(nameAttr) && nameAttr.Equals("robots", StringComparison.OrdinalIgnoreCase))
                    {
                        string contentAttr = element.GetAttribute("content");
                        Console.WriteLine($"Meta robots tag found: content=\"{contentAttr}\"");
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Meta robots tag with noindex not found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}