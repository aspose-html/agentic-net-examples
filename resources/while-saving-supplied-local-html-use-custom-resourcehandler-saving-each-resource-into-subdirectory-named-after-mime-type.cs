// While saving supplied local HTML, use a custom ResourceHandler that saves each resource into a subdirectory named after its MIME type.

using System;
using System.IO;

class MimeFolderResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _basePath;

    public MimeFolderResourceHandler(string basePath)
    {
        _basePath = basePath;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine folder name based on MIME type
        string mime = string.IsNullOrEmpty(resource.MimeType) ? "unknown" : resource.MimeType;
        string mimeFolder = Path.Combine(_basePath, mime);
        Directory.CreateDirectory(mimeFolder);

        // Determine a file name for the resource
        string fileName = Path.GetFileName(resource.OriginalUrl.Pathname);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = Guid.NewGuid().ToString() + ".bin";
        }

        string filePath = Path.Combine(mimeFolder, fileName);

        // Set the output URL for the resource
        resource.OutputUrl = new Aspose.Html.Url(filePath);

        // Save the resource content to the file
        using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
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
            // Prepare sample input HTML and resources
            string inputHtmlPath = "sample.html";
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath,
                    "<html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><img src=\"image.png\"/></body></html>");
                File.WriteAllText("style.css", "body { background:#f0f0f0; }");
                File.WriteAllBytes("image.png", new byte[0]);
            }

            // Define output folder and copy HTML there
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);
            string outputHtmlPath = Path.Combine(outputFolder, "result.html");
            File.Copy(inputHtmlPath, outputHtmlPath, true);

            // Load the document from the copied HTML file
            var document = new Aspose.Html.HTMLDocument(outputHtmlPath);

            // Configure save options
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create and assign the custom resource handler
            var handler = new MimeFolderResourceHandler(outputFolder);

            // Save the document using the custom handler
            document.Save(handler, options);

            Console.WriteLine("HTML saved to: " + outputHtmlPath);
            Console.WriteLine("Resources saved under subfolders of: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}