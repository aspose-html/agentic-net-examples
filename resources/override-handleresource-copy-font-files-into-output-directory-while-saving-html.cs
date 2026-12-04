// Override HandleResource to copy font files into the output directory while saving HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class FontCopyResourceHandler : ResourceHandler
{
    private readonly string _outputDirectory;

    public FontCopyResourceHandler(string outputDirectory)
    {
        _outputDirectory = outputDirectory;
        Directory.CreateDirectory(_outputDirectory);
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        if (resource.MimeType.Type == "font")
        {
            string fileName = Path.GetFileName(resource.OriginalUrl.Href);
            string outputPath = Path.Combine(_outputDirectory, fileName);
            resource.OutputUrl = new Url(outputPath);
            using (FileStream stream = File.OpenWrite(outputPath))
            {
                resource.Save(stream, context);
            }
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputHtmlPath = "sample.html";
            string outputDir = "output";

            // Create sample HTML with a font reference
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<style>
@font-face {
    font-family: 'SampleFont';
    src: url('fonts/sample.ttf');
}
body { font-family: 'SampleFont'; }
</style>
</head>
<body>
<p>Hello, world!</p>
</body>
</html>";
            File.WriteAllText(inputHtmlPath, htmlContent);

            // Create dummy font file
            string fontDir = Path.Combine(Path.GetDirectoryName(inputHtmlPath), "fonts");
            Directory.CreateDirectory(fontDir);
            string fontPath = Path.Combine(fontDir, "sample.ttf");
            File.WriteAllBytes(fontPath, new byte[0]);

            // Load the HTML document
            Configuration configuration = new Configuration();
            HTMLDocument document = new HTMLDocument(inputHtmlPath, configuration);

            // Save with custom resource handler to copy fonts
            FontCopyResourceHandler handler = new FontCopyResourceHandler(outputDir);
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save(handler, saveOptions);

            Console.WriteLine("HTML saved and font resources copied to: " + outputDir);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}