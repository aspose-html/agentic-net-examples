// While saving supplied local HTML, create a custom ResourceHandler that overrides HandleResourceAsync to asynchronously write resources to disk during SaveAsync.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Synchronous handling not used in this example.
    }

    public override async Task HandleResourceAsync(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context, CancellationToken cancellationToken)
    {
        try
        {
            string outputDir = "resources";
            Directory.CreateDirectory(outputDir);

            string fileName = Path.GetFileName(resource.OriginalReference);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = Guid.NewGuid().ToString() + ".bin";
            }

            string outputPath = Path.Combine(outputDir, fileName);
            resource.OutputUrl = new Aspose.Html.Url(outputPath);

            using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                resource.Save(fileStream, context);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling resource: {ex.Message}");
        }

        await Task.CompletedTask;
    }
}

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file with an external resource.
            string inputPath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <img src=""https://example.com/image.png"" alt=""Sample Image"" />
</body>
</html>";
            File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document from the file.
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure save options.
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create and use the custom resource handler.
            var handler = new MyResourceHandler();

            // Save the document asynchronously, resources will be written to disk by the handler.
            await document.SaveAsync(handler, options, CancellationToken.None);

            Console.WriteLine("HTML document saved successfully with resources handled.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}