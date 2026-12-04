// Use a custom base URI when loading HTML from string to correctly resolve relative image paths.

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Sample HTML with a relative image path
            string htmlContent = "<html><body><img src=\"150\" alt=\"Sample\"/></body></html>";
            // Base URI to resolve the relative image path
            string baseUri = "https://via.placeholder.com/";
            // Output file path
            string outputPath = "output.html";

            // Load HTML from string with custom base URI
            using (HTMLDocument document = new HTMLDocument(htmlContent, baseUri))
            using (HttpClient httpClient = new HttpClient())
            {
                HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Element imageElement = (Element)images[i];
                    string src = imageElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                    {
                        continue;
                    }

                    // Resolve the relative URL against the document's base URI
                    Uri baseUriObj = new Uri(document.BaseURI, UriKind.Absolute);
                    Uri resolvedUri = new Uri(baseUriObj, src);

                    // Download the image data
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(resolvedUri.AbsoluteUri);
                    string mimeType = GetMimeType(Path.GetExtension(resolvedUri.AbsolutePath));
                    string dataUri = "data:" + mimeType + ";base64," + Convert.ToBase64String(imageBytes);

                    // Replace the src attribute with the data URI
                    imageElement.SetAttribute("src", dataUri);
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("HTML saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string GetMimeType(string extension)
    {
        switch (extension.ToLowerInvariant())
        {
            case ".png": return "image/png";
            case ".jpg":
            case ".jpeg": return "image/jpeg";
            case ".gif": return "image/gif";
            case ".svg": return "image/svg+xml";
            case ".webp": return "image/webp";
            default: return "application/octet-stream";
        }
    }
}