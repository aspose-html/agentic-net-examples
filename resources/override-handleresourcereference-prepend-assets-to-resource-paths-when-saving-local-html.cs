// While saving supplied local HTML, override HandleResourceReference to prepend "/assets/" to all resource paths in the saved document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src=\"image.png\" alt=\"Sample Image\" /></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure save options
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Use custom resource handler to prepend "/assets/" to all resource references
            var handler = new CustomResourceHandler();

            // Save to a temporary file to avoid overwriting the original
            string tempPath = "temp.html";
            File.Copy(inputPath, tempPath, true);
            var tempDocument = new Aspose.Html.HTMLDocument(tempPath);
            tempDocument.Save(handler, options);
            File.Move(tempPath, outputPath, true);

            Console.WriteLine($"Document saved to '{outputPath}' with modified resource references.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom resource handler that prepends "/assets/" to each resource reference
class CustomResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // No custom resource saving logic; default handling is sufficient for this example.
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string originalReference = resource.OriginalReference ?? string.Empty;
        return "/assets/" + originalReference;
    }
}