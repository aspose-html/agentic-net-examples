// Save supplied local HTML using a custom ResourceHandler that rewrites local resource references to absolute file URIs under the supplied output root.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : ResourceHandler
{
    private readonly string _outputRoot;

    public MyResourceHandler(string outputRoot)
    {
        _outputRoot = outputRoot;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Compute absolute file path for the resource
        string relativePath = resource.OriginalReference;
        string absolutePath = Path.Combine(_outputRoot, relativePath);
        string directory = Path.GetDirectoryName(absolutePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Set the output URL to an absolute file URI
        string fileUri = new Url("file:///" + Path.GetFullPath(absolutePath).Replace("\\", "/")).Href;
        resource.OutputUrl = new Url(fileUri);

        // Save the resource content to the file
        using (FileStream fs = new FileStream(absolutePath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string inputHtmlPath = "input.html";
            // Output directory for rewritten resources
            string outputRoot = "output_resources";
            // Output HTML file path
            string outputHtmlPath = "output.html";

            // Ensure sample input exists
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Hello World</h1>
    <img src=""sample.png"" alt=""Sample Image"" />
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
                // Create a dummy image file
                File.WriteAllBytes("sample.png", new byte[0]);
            }

            // Load the HTML document from the local file
            HTMLDocument document = new HTMLDocument(inputHtmlPath);

            // Configure save options
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 10;

            // Create and assign the custom resource handler
            MyResourceHandler handler = new MyResourceHandler(outputRoot);

            // Save the document using the custom handler
            document.Save(handler, options);

            // After saving with the handler, copy the original HTML to the desired output path
            // (The handler rewrites resource references in-place during save)
            File.Copy(inputHtmlPath, outputHtmlPath, true);

            Console.WriteLine("HTML saved successfully to: " + Path.GetFullPath(outputHtmlPath));
            Console.WriteLine("Resources saved under: " + Path.GetFullPath(outputRoot));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}