// Save supplied local HTML with resources restricted to a supplied local asset folder by a custom ResourceHandler that canonicalizes paths and rewrites references.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string inputPath = "input.html";
            string outputPath = "output.html";
            string assetsFolder = "assets";

            // Ensure the assets folder exists
            Directory.CreateDirectory(assetsFolder);

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image.png\" /><link rel=\"stylesheet\" href=\"style.css\" /></body></html>");
                // Create dummy resources
                File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "image.png"), new byte[] { 0x89, 0x50, 0x4E, 0x47 });
                File.WriteAllText(Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "style.css"), "body { background-color: #f0f0f0; }");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure save options
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create and use the custom resource handler
            var handler = new MyResourceHandler(outputPath, assetsFolder);
            document.Save(handler, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom resource handler that saves resources into a specific folder
class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputHtmlPath;
    private readonly string _assetsFolder;

    public MyResourceHandler(string outputHtmlPath, string assetsFolder)
    {
        _outputHtmlPath = outputHtmlPath;
        _assetsFolder = assetsFolder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine if the resource is the main HTML document
        string originalPath = resource.OriginalUrl.Pathname ?? string.Empty;
        if (originalPath.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
            originalPath.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
        {
            // Save the main HTML document
            resource.OutputUrl = new Aspose.Html.Url(_outputHtmlPath);
            using (var stream = new FileStream(_outputHtmlPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(stream, context);
            }
        }
        else
        {
            // Save other resources (images, CSS, etc.) into the assets folder
            string fileName = Path.GetFileName(originalPath);
            string assetPath = Path.Combine(_assetsFolder, fileName);
            resource.OutputUrl = new Aspose.Html.Url(assetPath);
            using (var stream = new FileStream(assetPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(stream, context);
            }
        }
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string originalPath = resource.OriginalUrl.Pathname ?? string.Empty;
        if (originalPath.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
            originalPath.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
        {
            // Reference to the main HTML document (use just the file name)
            return Path.GetFileName(_outputHtmlPath).Replace("\\", "/");
        }
        else
        {
            // Reference to an asset (relative path inside the assets folder)
            string fileName = Path.GetFileName(originalPath);
            return Path.Combine("assets", fileName).Replace("\\", "/");
        }
    }
}