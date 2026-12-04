// Save supplied local HTML with a custom ResourceHandler that saves only style resources to a "styles" folder while saving HTML.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html;

class StyleResourceHandler : ResourceHandler
{
    private readonly string _baseDirectory;

    public StyleResourceHandler(string baseDirectory)
    {
        _baseDirectory = baseDirectory;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine MIME type
        string type = resource.MimeType.Type;
        string subType = resource.MimeType.SubType;

        // Prepare output path
        string outputPath = null;

        if (type == "text" && subType == "css")
        {
            // Save CSS files into "styles" subfolder
            string stylesFolder = Path.Combine(_baseDirectory, "styles");
            Directory.CreateDirectory(stylesFolder);
            string fileName = Path.GetFileName(resource.OriginalReference);
            outputPath = Path.Combine(stylesFolder, string.IsNullOrEmpty(fileName) ? "style.css" : fileName);
        }
        else if (type == "text" && subType == "html")
        {
            // Save the main HTML document
            outputPath = Path.Combine(_baseDirectory, "output.html");
        }
        else
        {
            // Ignore other resources
            return;
        }

        // Set the output URL for the resource
        resource.OutputUrl = new Aspose.Html.Url(outputPath);

        // Write the resource content to the file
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
            // Prepare input HTML and CSS files
            string inputHtmlPath = "sample.html";
            string inputCssPath = "style.css";

            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath,
@"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""style.css"">
    <title>Sample</title>
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
</body>
</html>");
            }

            if (!File.Exists(inputCssPath))
            {
                File.WriteAllText(inputCssPath,
@"body { background-color: #f0f0f0; }
h1 { color: #333333; }");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Configure save options
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Define output directory
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);
            Directory.CreateDirectory(Path.Combine(outputDir, "styles"));

            // Save using custom resource handler
            var handler = new StyleResourceHandler(outputDir);
            document.Save(handler, options);

            Console.WriteLine("HTML saved to: " + Path.Combine(outputDir, "output.html"));
            Console.WriteLine("CSS resources saved to: " + Path.Combine(outputDir, "styles"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}