// Capture HTML resources in memory by saving the document with custom MemoryResourceHandler and list resource URIs.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MemoryResourceHandler : ResourceHandler
{
    public List<Url> ResourceUrls { get; } = new List<Url>();
    public Dictionary<string, MemoryStream> Resources { get; } = new Dictionary<string, MemoryStream>();

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Assign a placeholder output URL
        Url placeholder = new Url("memory://" + resource.OriginalUrl.Href);
        resource.OutputUrl = placeholder;

        // Capture the resource content into a memory stream
        MemoryStream ms = new MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;

        Resources[resource.OriginalUrl.Href] = ms;
        ResourceUrls.Add(resource.OriginalUrl);
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Return the placeholder URL as the reference
        return resource.OutputUrl.Href;
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string html = "<html><head><link rel=\"stylesheet\" href=\"style.css\"><script src=\"script.js\"></script></head><body><img src=\"image.png\"/></body></html>";
            string baseUrl = "https://example.com/";

            HTMLDocument document = new HTMLDocument(html, baseUrl);

            MemoryResourceHandler handler = new MemoryResourceHandler();

            // Save the document using the custom resource handler to capture resources in memory
            document.Save(handler, HTMLSaveFormat.Original);

            // List captured resource URIs
            Console.WriteLine("Captured resource URIs:");
            foreach (Url url in handler.ResourceUrls)
            {
                Console.WriteLine(url.Href);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}