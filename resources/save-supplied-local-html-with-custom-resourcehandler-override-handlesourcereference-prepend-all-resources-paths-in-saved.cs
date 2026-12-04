// Save supplied local HTML with a custom ResourceHandler that override HandleResourceReference to prepend "./resources/" to all resource paths in the saved HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : ResourceHandler
{
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // No custom handling; let default behavior (resources are not saved)
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Prepend "./resources/" to the original reference path
        return "./resources/" + resource.OriginalReference;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Hello World</h1>
    <img src=""image.png"" alt=""Sample Image"" />
</body>
</html>";
            File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document from the local file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure save options
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 10;

            // Save the document using the custom resource handler
            document.Save(new MyResourceHandler(), options);

            Console.WriteLine("HTML saved with custom resource references.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}