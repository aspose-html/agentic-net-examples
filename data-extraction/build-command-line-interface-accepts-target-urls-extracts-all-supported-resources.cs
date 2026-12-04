// Build a command‑line interface that accepts target URLs and extracts all supported resources.

using System;
using System.IO;
using System.Net.Http;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Net;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] targetUrls;
            if (args != null && args.Length > 0)
            {
                targetUrls = args;
            }
            else
            {
                targetUrls = new string[] { "https://example.com" };
            }

            string outputRoot = Path.Combine(Directory.GetCurrentDirectory(), "ExtractedResources");
            Directory.CreateDirectory(outputRoot);

            using (HttpClient httpClient = new HttpClient())
            {
                foreach (string targetUrl in targetUrls)
                {
                    // Load the HTML document from the URL
                    HTMLDocument document = new HTMLDocument(targetUrl);

                    // Create a subfolder for this URL's resources
                    string hostPart = new Uri(targetUrl).Host;
                    string urlOutputDir = Path.Combine(outputRoot, hostPart);
                    Directory.CreateDirectory(urlOutputDir);

                    // Extract images
                    ExtractResources(document, "img", "src", new string[] { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".svg" }, urlOutputDir, httpClient);

                    // Extract stylesheets
                    ExtractResources(document, "link", "href", new string[] { ".css" }, urlOutputDir, httpClient, (element) =>
                    {
                        string rel = element.GetAttribute("rel");
                        return !string.IsNullOrEmpty(rel) && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase);
                    });

                    // Extract scripts
                    ExtractResources(document, "script", "src", new string[] { ".js" }, urlOutputDir, httpClient);
                }
            }

            Console.WriteLine("Resource extraction completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void ExtractResources(HTMLDocument document, string tagName, string attributeName, string[] allowedExtensions, string outputDir, HttpClient httpClient, Func<Element, bool> additionalFilter = null)
    {
        HTMLCollection elements = document.GetElementsByTagName(tagName);
        for (int i = 0; i < elements.Length; i++)
        {
            Element element = (Element)elements[i];
            if (additionalFilter != null && !additionalFilter(element))
                continue;

            string attrValue = element.GetAttribute(attributeName);
            if (string.IsNullOrEmpty(attrValue))
                continue;

            Url resourceUrl = new Url(attrValue, document.BaseURI);
            string urlString = resourceUrl.Href;
            string extension = Path.GetExtension(urlString);
            bool isAllowed = false;
            foreach (string ext in allowedExtensions)
            {
                if (extension.Equals(ext, StringComparison.OrdinalIgnoreCase))
                {
                    isAllowed = true;
                    break;
                }
            }
            if (!isAllowed)
                continue;

            byte[] data = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();
            string fileName = Path.GetFileName(urlString);
            if (string.IsNullOrEmpty(fileName))
            {
                // Fallback to a generated name if URL does not contain a file name
                fileName = Guid.NewGuid().ToString() + extension;
            }
            string savePath = Path.Combine(outputDir, fileName);
            File.WriteAllBytes(savePath, data);
        }
    }
}