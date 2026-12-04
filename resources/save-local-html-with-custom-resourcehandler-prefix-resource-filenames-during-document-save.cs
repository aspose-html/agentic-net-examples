// While saving supplied local HTML, use a custom ResourceHandler that prefixes all saved resource filenames with "resource_" during document save.

using System;
using System.IO;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public MyResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string originalFileName = Path.GetFileName(resource.OriginalUrl.Href);
        string newFileName = "resource_" + originalFileName;
        string outputPath = Path.Combine(_outputFolder, newFileName);

        // Ensure the output directory exists
        Directory.CreateDirectory(_outputFolder);

        using (FileStream stream = File.OpenWrite(outputPath))
        {
            resource.Save(stream, context);
        }

        // Set the output URL for reference (optional)
        resource.OutputUrl = new Aspose.Html.Url(outputPath);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputHtmlPath = "sample.html";
            string outputFolder = "output";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string htmlContent = "<html><body><h1>Hello World</h1><img src=\"https://example.com/image.png\" /></body></html>";
                File.WriteAllText(inputHtmlPath, htmlContent);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Configure save options (optional settings)
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create and use the custom resource handler
            MyResourceHandler handler = new MyResourceHandler(outputFolder);
            document.Save(handler, options);

            Console.WriteLine("Document saved successfully with resources prefixed by \"resource_\".");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}