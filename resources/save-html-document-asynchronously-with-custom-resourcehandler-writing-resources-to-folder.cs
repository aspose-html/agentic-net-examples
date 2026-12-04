// Save an HTMLDocument asynchronously using HTMLDocument.SaveAsync with a custom ResourceHandler that writes resources to a folder.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "input");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create sample HTML and CSS files
            string htmlPath = Path.Combine(inputFolder, "index.html");
            string cssPath = Path.Combine(inputFolder, "style.css");
            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body>Hello World</body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure save options
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create custom resource handler
            var handler = new FileResourceHandler(outputFolder);

            // Save asynchronously
            document.SaveAsync(handler, options, CancellationToken.None).GetAwaiter().GetResult();

            Console.WriteLine("Document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom resource handler that writes each resource to a specified folder
class FileResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public FileResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
        Directory.CreateDirectory(_outputFolder);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine a safe file name for the resource
        string fileName = Path.GetFileName(resource.OriginalReference);
        string fullPath = Path.Combine(_outputFolder, fileName);

        // Set the output URL for the resource
        string fileUrl = new Uri(fullPath).AbsoluteUri;
        resource.OutputUrl = new Aspose.Html.Url(fileUrl);

        // Save the resource to the file system
        using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(stream, context);
        }
    }
}