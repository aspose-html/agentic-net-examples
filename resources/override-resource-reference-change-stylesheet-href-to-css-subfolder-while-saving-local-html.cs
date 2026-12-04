// While saving supplied local HTML, override HandleResourceReference to change link href attributes for stylesheets to a "css" subfolder.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello World</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Prepare a simple CSS file (optional, just to have a resource)
            string cssPath = "style.css";
            string cssContent = "body { font-family: Arial; }";
            File.WriteAllText(cssPath, cssContent);

            // Output folder where the document and resources will be saved
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Save using custom resource handler that rewrites CSS hrefs to a "css" subfolder
            CssPathResourceHandler handler = new CssPathResourceHandler(outputFolder);
            document.Save(handler);
            
            Console.WriteLine("Document saved with rewritten CSS links.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom resource handler that changes CSS href references to a "css" subfolder
class CssPathResourceHandler : ResourceHandler
{
    private readonly string _outputFolder;

    public CssPathResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine the file name of the resource
        string fileName = Path.GetFileName(resource.OriginalReference);
        string targetPath = Path.Combine(_outputFolder, fileName);

        // Ensure the directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(targetPath));

        // Set the output URL for the resource
        resource.OutputUrl = new Url(targetPath);

        // Save the resource content to the target path
        using (FileStream fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // If the resource is a CSS file, rewrite its reference to the "css" subfolder
        if (resource.MimeType.Type == "text" && resource.MimeType.SubType == "css")
        {
            string fileName = Path.GetFileName(resource.OriginalReference);
            return "css/" + fileName;
        }

        // Default handling for other resources
        return base.HandleResourceReference(resource, context);
    }
}