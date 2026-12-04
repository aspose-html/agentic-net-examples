// While saving supplied local HTML, use a custom ResourceHandler that appends the resource's MIME type as a suffix to its saved filename.

using System;
using System.IO;
using Aspose.Html.Saving.ResourceHandlers;

class CustomResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public CustomResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
        Directory.CreateDirectory(_outputFolder);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine a base file name
        string originalRef = resource.OriginalReference ?? "resource";
        string fileName = Path.GetFileName(originalRef);
        if (string.IsNullOrEmpty(fileName))
            fileName = "resource";

        // Build MIME type suffix
        string mimeSuffix = $"{resource.MimeType.Type}_{resource.MimeType.SubType}";
        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        string extension = Path.GetExtension(fileName);
        string newFileName = $"{nameWithoutExt}_{mimeSuffix}{extension}";

        // Full output path
        string outputPath = Path.Combine(_outputFolder, newFileName);

        // Set the output URL for the resource
        string urlString = new Uri(outputPath).AbsoluteUri;
        resource.OutputUrl = new Aspose.Html.Url(urlString);

        // Save the resource content to the file
        using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(stream, context);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string sourcePath = "sample.html";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"https://example.com/image.png\" /></body></html>");
            }

            // Output folder for saved HTML and resources
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath))
            {
                // Save the main HTML file
                string outputHtmlPath = Path.Combine(outputFolder, "output.html");
                document.Save(outputHtmlPath);

                // Save resources with custom handler
                var handler = new CustomResourceHandler(outputFolder);
                document.Save(handler);
            }

            Console.WriteLine("HTML and resources saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}