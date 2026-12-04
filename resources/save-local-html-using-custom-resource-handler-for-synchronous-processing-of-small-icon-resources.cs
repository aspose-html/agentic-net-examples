// While saving supplied local HTML, use a custom ResourceHandler with HandleResource to process small icon resources synchronously during save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : ResourceHandler
{
    private readonly string _outputFolder;

    public MyResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Process only image resources (e.g., small icons)
        if (resource.MimeType.Type == "image")
        {
            string fileName = Path.GetFileName(resource.OriginalUrl.Pathname);
            string outPath = Path.Combine(_outputFolder, fileName);

            // Set the output URL for the resource
            resource.OutputUrl = new Url(outPath);

            // Save the resource synchronously
            using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(fs, context);
            }
        }
        else
        {
            // For other resources, use default handling (ignore)
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML
            string inputHtmlPath = "sample.html";
            if (!File.Exists(inputHtmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                     "<h1>Hello World</h1>" +
                                     "<img src=\"icon.png\" alt=\"Icon\"/>" +
                                     "</body></html>";
                File.WriteAllText(inputHtmlPath, htmlContent);
            }

            // Prepare a dummy small icon file
            string iconPath = "icon.png";
            if (!File.Exists(iconPath))
            {
                // Create a minimal PNG header (empty image)
                byte[] pngHeader = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };
                File.WriteAllBytes(iconPath, pngHeader);
            }

            // Output folder
            string outputFolder = "output";
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputHtmlPath);

            // Configure save options
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Save resources using custom handler
            MyResourceHandler handler = new MyResourceHandler(outputFolder);
            document.Save(handler, options);

            // Save the main HTML file
            string outputHtmlPath = Path.Combine(outputFolder, "saved.html");
            document.Save(outputHtmlPath, options);

            Console.WriteLine("HTML saved to: " + outputHtmlPath);
            Console.WriteLine("Resources processed and saved to: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}