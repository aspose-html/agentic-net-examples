// While saving supplied local HTML, override HandleResourceReference to remove "./" prefix from resource paths for cleaner stored paths.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class CustomResourceHandler : ResourceHandler
{
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Use default handling for the resource content.
        // Ensure the output URL is set to the original reference (may be adjusted later).
        resource.OutputUrl = new Url(resource.OriginalReference);
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        string reference = resource.OriginalReference;
        if (reference.StartsWith("./"))
        {
            reference = reference.Substring(2);
        }
        return reference;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML file.
            string sourcePath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""./image.png"" alt=""Sample Image"" />
</body>
</html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Load the HTML document.
            HTMLDocument document = new HTMLDocument(sourcePath);

            // Configure save options.
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Save using custom resource handler to adjust resource references.
            CustomResourceHandler handler = new CustomResourceHandler();
            document.Save(handler, options);

            // Move the saved file to a distinct output path.
            string outputPath = "output.html";
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
            File.Move(sourcePath, outputPath);

            Console.WriteLine($"HTML saved to '{outputPath}' with cleaned resource references.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}