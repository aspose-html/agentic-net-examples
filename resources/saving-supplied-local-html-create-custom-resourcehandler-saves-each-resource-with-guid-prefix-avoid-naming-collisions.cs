// While saving supplied local HTML, create a custom ResourceHandler that saves each resource with a GUID prefix to avoid naming collisions.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving.ResourceHandlers;

class GuidPrefixResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();
    private readonly string _directory;

    public GuidPrefixResourceHandler(string directory) : base(directory)
    {
        _directory = directory;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string guid = Guid.NewGuid().ToString("N");
        string originalFileName = Path.GetFileName(resource.OriginalUrl?.Pathname ?? "resource");
        string newFileName = guid + "_" + originalFileName;
        string newPath = Path.Combine(_directory, newFileName);
        resource.OutputUrl = new Aspose.Html.Url(newPath);
        base.HandleResource(resource, context);
        Resources.Add(resource);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputHtml = "input.html";
            string outputHtml = "output.html";
            string resourceDir = "resources";

            Directory.CreateDirectory(resourceDir);

            if (!File.Exists(inputHtml))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1><img src=\"sample.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(inputHtml, sampleHtml);
                string imagePath = Path.Combine(Path.GetDirectoryName(inputHtml) ?? "", "sample.png");
                if (!File.Exists(imagePath))
                {
                    File.WriteAllBytes(imagePath, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
                }
            }

            var document = new Aspose.Html.HTMLDocument(inputHtml);
            var resourceHandler = new GuidPrefixResourceHandler(resourceDir);
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            document.Save(resourceHandler, options);

            string savedHtmlPath = Path.Combine(resourceDir, "index.html");
            if (File.Exists(savedHtmlPath))
            {
                File.Copy(savedHtmlPath, outputHtml, true);
                Console.WriteLine($"HTML saved to '{outputHtml}'.");
            }
            else
            {
                Console.WriteLine("Saved HTML file not found.");
            }

            Console.WriteLine("Saved resources:");
            foreach (var res in resourceHandler.Resources)
            {
                Console.WriteLine($"{res.MimeType?.Type}/{res.MimeType?.SubType} -> {res.OutputUrl?.Href}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}