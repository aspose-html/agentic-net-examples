// While saving supplied local HTML, create a custom ResourceHandler that overrides HandleResourceReference to rewrite resource references as relative paths.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><img src=\"image.png\"/></body></html>");
            }

            // Create a dummy resource file referenced by the sample HTML
            string imagePath = "image.png";
            if (!File.Exists(imagePath))
            {
                // Write an empty PNG file (placeholder)
                File.WriteAllBytes(imagePath, new byte[0]);
            }

            // Load the HTML document from the local file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure HTML save options
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create and use a custom resource handler
            CustomResourceHandler handler = new CustomResourceHandler(outputPath);
            document.Save(handler, options);

            Console.WriteLine("Document saved with custom resource handling.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom resource handler that rewrites resource references as relative paths
class CustomResourceHandler : ResourceHandler
{
    private readonly string _outputPath;

    public CustomResourceHandler(string outputPath)
    {
        _outputPath = outputPath;
    }

    // Save each resource to a memory stream (placeholder implementation)
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Set the output URL for the resource (same folder as the main output)
        string resourceFileName = Path.GetFileName(resource.OriginalReference);
        string resourceFullPath = Path.Combine(Path.GetDirectoryName(_outputPath) ?? "", resourceFileName);
        resource.OutputUrl = new Url(resourceFullPath);

        // Write resource content to a memory stream (no actual file output)
        using (MemoryStream ms = new MemoryStream())
        {
            resource.Save(ms, context);
        }
    }

    // Rewrite resource references to be relative (just the file name)
    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        return Path.GetFileName(resource.OriginalReference);
    }
}