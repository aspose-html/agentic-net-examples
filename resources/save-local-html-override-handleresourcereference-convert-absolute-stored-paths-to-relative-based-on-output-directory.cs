// While saving supplied local HTML, override HandleResourceReference to convert absolute stored paths to relative paths based on the output directory.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputDir;

    public MyResourceHandler(string outputDir)
    {
        _outputDir = outputDir;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Ensure output directory exists
        System.IO.Directory.CreateDirectory(_outputDir);

        // Determine file name from original URL
        string fileName = System.IO.Path.GetFileName(resource.OriginalUrl.Pathname);
        string outputPath = System.IO.Path.Combine(_outputDir, fileName);

        // Save the resource to the file
        using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(stream, context);
        }

        // Set the output URL for the resource
        resource.OutputUrl = new Aspose.Html.Url(outputPath);
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Return a relative reference (just the file name) for the saved resource
        return System.IO.Path.GetFileName(resource.OutputUrl.Pathname);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file
            string sourcePath = "sample.html";
            // Output directory for resources
            string outputDir = "output";
            // Final saved HTML file path
            string outputPath = System.IO.Path.Combine(outputDir, "saved.html");

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string htmlContent = "<html><head><title>Test</title></head><body><img src=\"image.png\"/></body></html>";
                System.IO.File.WriteAllText(sourcePath, htmlContent);
            }

            // Ensure a dummy image exists for the resource reference
            string imagePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(sourcePath) ?? "", "image.png");
            if (!System.IO.File.Exists(imagePath))
            {
                System.IO.File.WriteAllBytes(imagePath, new byte[0]);
            }

            // Load the HTML document from the file system
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Create and assign the custom resource handler
            MyResourceHandler handler = new MyResourceHandler(outputDir);
            document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);

            // Move the main HTML file to the desired output location
            string savedFileName = System.IO.Path.GetFileName(sourcePath);
            if (System.IO.File.Exists(savedFileName))
            {
                System.IO.Directory.CreateDirectory(outputDir);
                System.IO.File.Move(savedFileName, outputPath, true);
            }

            Console.WriteLine("HTML saved successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}