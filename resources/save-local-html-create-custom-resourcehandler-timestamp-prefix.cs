// While saving supplied local HTML, create a custom ResourceHandler that saves each resource with a timestamp prefix formatted as "yyyyMMdd_".

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving.ResourceHandlers;

class TimestampResourceHandler : FileSystemResourceHandler
{
    private readonly string _directory;

    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();

    public TimestampResourceHandler(string directory) : base(directory)
    {
        _directory = directory;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Resources.Add(resource);

        string originalUrl = resource.OriginalUrl != null ? resource.OriginalUrl.Href : string.Empty;
        string fileName = Path.GetFileName(originalUrl);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = "resource";
        }

        string timestampPrefix = DateTime.Now.ToString("yyyyMMdd_");
        string newFileName = timestampPrefix + fileName;
        string newPath = Path.Combine(_directory, newFileName);

        resource.OutputUrl = new Aspose.Html.Url(newPath);

        base.HandleResource(resource, context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML
            string inputHtmlPath = "input.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Hello World</h1>
<img src=""https://example.com/image.png"" alt=""Example Image"" />
</body>
</html>";
            File.WriteAllText(inputHtmlPath, htmlContent);

            // Directory to store resources
            string resourceDirectory = "resources";
            Directory.CreateDirectory(resourceDirectory);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                // Create custom resource handler
                TimestampResourceHandler handler = new TimestampResourceHandler(resourceDirectory);

                // Set save options
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.ResourceHandlingOptions.MaxHandlingDepth = 5;

                // Save the document while handling resources
                document.Save(handler, options);

                // Optionally save the HTML to a new file
                string outputHtmlPath = "output.html";
                document.Save(outputHtmlPath);
            }

            Console.WriteLine("HTML saved and resources stored with timestamp prefixes.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}