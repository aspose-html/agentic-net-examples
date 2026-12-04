// Save an HTMLDocument synchronously using HTMLDocument.Save with a custom ResourceHandler that embeds images as base64 data URLs.

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Aspose.Html.Saving.ResourceHandlers;

class Base64ImageResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputPath;

    public Base64ImageResourceHandler(string outputPath)
    {
        _outputPath = outputPath;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Main HTML document
        if (string.IsNullOrEmpty(resource.OriginalReference))
        {
            resource.OutputUrl = new Aspose.Html.Url(_outputPath);
            return;
        }

        // Embed image resources as base64 data URLs
        if (resource.MimeType.Type == "image")
        {
            using (var ms = new MemoryStream())
            {
                resource.Save(ms, context);
                string base64 = Convert.ToBase64String(ms.ToArray());
                string dataUri = $"data:{resource.MimeType};base64,{base64}";
                resource.OutputUrl = new Aspose.Html.Url(dataUri);
            }
        }
        else
        {
            // For other resources, keep original reference
            resource.OutputUrl = new Aspose.Html.Url(resource.OriginalReference);
        }
    }
}

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><img src=\"https://via.placeholder.com/150\" alt=\"sample\"/></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            using (var httpClient = new HttpClient())
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imageElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imageElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                    {
                        continue;
                    }

                    Uri baseUri = new Uri(document.BaseURI, UriKind.Absolute);
                    Uri resolvedUri = new Uri(baseUri, src);
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(resolvedUri.AbsoluteUri);
                    string mimeType = GetMimeType(Path.GetExtension(resolvedUri.AbsolutePath));
                    string dataUri = "data:" + mimeType + ";base64," + Convert.ToBase64String(imageBytes);
                    imageElement.SetAttribute("src", dataUri);
                }

                // Save using custom ResourceHandler
                var handler = new Base64ImageResourceHandler(outputPath);
                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                document.Save(handler, saveOptions);
            }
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