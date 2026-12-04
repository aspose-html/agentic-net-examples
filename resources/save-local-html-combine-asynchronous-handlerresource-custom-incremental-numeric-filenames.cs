// While saving supplied local HTML, combine asynchronous HandleResourceAsync with a custom naming scheme using incremental numeric filenames.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class CustomResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputDir;
    private int _counter = 1;

    public CustomResourceHandler(string outputDir)
    {
        _outputDir = outputDir;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Synchronous fallback to async implementation
        HandleResourceAsync(resource, context, CancellationToken.None).GetAwaiter().GetResult();
    }

    public override async Task HandleResourceAsync(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context, CancellationToken cancellationToken)
    {
        // Determine file extension from MIME type
        string extension = resource.MimeType.SubType; // e.g., "png", "jpeg", "css"
        string fileName = $"{_counter++}.{extension}";
        string filePath = Path.Combine(_outputDir, fileName);

        // Set the output URL for the resource
        resource.OutputUrl = new Aspose.Html.Url(filePath);

        // Save the resource content to the file
        using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }

        await Task.CompletedTask;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"https://example.com/image.png\" /></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Save with custom resource handler
            var handler = new CustomResourceHandler(outputDir);
            document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);

            Console.WriteLine("HTML saved with resources to: " + outputDir);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}