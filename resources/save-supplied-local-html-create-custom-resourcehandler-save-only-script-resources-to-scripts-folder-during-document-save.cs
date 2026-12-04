// While saving supplied local HTML, create a custom ResourceHandler that saves only script resources to a "scripts" folder during document save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class ScriptResourceHandler : ResourceHandler
{
    private readonly string _scriptsFolder;

    public ScriptResourceHandler(string scriptsFolder)
    {
        _scriptsFolder = scriptsFolder;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Save only JavaScript resources
        if ((resource.MimeType.Type == "application" && resource.MimeType.SubType == "javascript") ||
            (resource.MimeType.Type == "text" && resource.MimeType.SubType == "javascript"))
        {
            Directory.CreateDirectory(_scriptsFolder);
            string fileName = Path.GetFileName(resource.OriginalUrl.Href);
            string outPath = Path.Combine(_scriptsFolder, fileName);
            string outUrlString = "file:///" + Path.GetFullPath(outPath).Replace("\\", "/");
            resource.OutputUrl = new Url(outUrlString);
            using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(fs, context);
            }
        }
        // Other resources are ignored (discarded)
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
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""script.js""></script>
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
                // Create a dummy script file to be referenced
                File.WriteAllText("script.js", "console.log('Hello from script');");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure save options to discard all resources by default
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.Default = ResourceHandling.Discard;
            options.ResourceHandlingOptions.MaxHandlingDepth = 0;

            // Define output paths
            string outputPath = "output.html";
            string scriptsFolder = "scripts";

            // Save the document with custom resource handler
            document.Save(new ScriptResourceHandler(scriptsFolder), options);
            // Move the main HTML file to the desired output location
            File.Copy(inputPath, outputPath, true);

            Console.WriteLine("Document saved to: " + Path.GetFullPath(outputPath));
            Console.WriteLine("Script resources saved to folder: " + Path.GetFullPath(scriptsFolder));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}