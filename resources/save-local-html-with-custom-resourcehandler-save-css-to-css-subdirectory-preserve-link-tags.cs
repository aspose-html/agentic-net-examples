// While saving supplied local HTML, use a custom ResourceHandler that saves each CSS file into a "css" subdirectory while preserving link tags.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : ResourceHandler
{
    private readonly string _outputDirectory;

    public MyResourceHandler(string outputDirectory)
    {
        _outputDirectory = outputDirectory;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Save only CSS resources into "css" subdirectory
        if (resource.MimeType.Type.Equals("text", StringComparison.OrdinalIgnoreCase) &&
            resource.MimeType.SubType.Equals("css", StringComparison.OrdinalIgnoreCase))
        {
            string fileName = Path.GetFileName(resource.OriginalUrl.Pathname);
            if (string.IsNullOrEmpty(fileName))
                fileName = "style.css";

            string cssDir = Path.Combine(_outputDirectory, "css");
            Directory.CreateDirectory(cssDir);

            string outputPath = Path.Combine(cssDir, fileName);
            string relativeUrl = Path.Combine("css", fileName).Replace('\\', '/');

            // Set the URL that will be written into the HTML document
            resource.OutputUrl = new Url(relativeUrl);

            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(fs, context);
            }
        }
        // Other resources are ignored (default handling)
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputDir = "output";

            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);

            // Create a minimal sample HTML file with a CSS link if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
                File.WriteAllText("style.css", "body { background-color: #f0f0f0; }");
            }

            // Load the HTML document from the local file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure save options (optional)
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 10;

            // Save using the custom resource handler
            MyResourceHandler handler = new MyResourceHandler(outputDir);
            document.Save(handler, options);

            // Move the saved HTML file to the output directory
            string outputHtmlPath = Path.Combine(outputDir, "index.html");
            File.Copy(inputPath, outputHtmlPath, true);

            Console.WriteLine($"HTML saved to: {outputHtmlPath}");
            Console.WriteLine($"CSS files saved to: {Path.Combine(outputDir, "css")}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}