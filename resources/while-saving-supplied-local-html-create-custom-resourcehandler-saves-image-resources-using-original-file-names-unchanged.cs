// While saving supplied local HTML, create a custom ResourceHandler that saves image resources using their original file names unchanged.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class ImageResourceHandler : ResourceHandler
{
    private readonly string _outputFolder;

    public ImageResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
        Directory.CreateDirectory(_outputFolder);
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Save only image resources using their original file names
        if (resource.MimeType.Type.Equals("image", StringComparison.OrdinalIgnoreCase))
        {
            string originalFileName = Path.GetFileName(resource.OriginalUrl.Href);
            string outputPath = Path.Combine(_outputFolder, originalFileName);

            // Set the output URL for the resource
            resource.OutputUrl = new Aspose.Html.Url(outputPath);

            // Save the resource to the file system
            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(fs, context);
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><body><img src=\"https://example.com/image.png\" /></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Output folder for saved resources and HTML
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);
            string outputHtmlPath = Path.Combine(outputFolder, "result.html");

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Configure save options
                HTMLSaveOptions saveOptions = new HTMLSaveOptions();
                saveOptions.ResourceHandlingOptions.MaxHandlingDepth = 5;

                // Create custom resource handler
                ImageResourceHandler handler = new ImageResourceHandler(outputFolder);

                // Save the document with the custom handler
                document.Save(handler, saveOptions);
                // Move the main HTML file to the desired output location
                File.Copy(inputPath, outputHtmlPath, true);
            }

            Console.WriteLine("HTML saved and image resources extracted to: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}