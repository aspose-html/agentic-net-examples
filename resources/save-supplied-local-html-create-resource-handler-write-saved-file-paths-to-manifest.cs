// While saving supplied local HTML, create a resource handler that writes each saved file path to a manifest.txt file.

using System;
using System.IO;

class ManifestResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;
    private readonly string _manifestPath;

    public ManifestResourceHandler(string outputFolder, string manifestPath)
    {
        _outputFolder = outputFolder;
        _manifestPath = manifestPath;
        Directory.CreateDirectory(_outputFolder);
        File.WriteAllText(_manifestPath, string.Empty);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string fileName = Path.GetFileName(resource.OriginalReference);
        if (string.IsNullOrEmpty(fileName))
        {
            string ext = "." + resource.MimeType.SubType;
            fileName = Guid.NewGuid().ToString() + ext;
        }

        string outputPath = Path.Combine(_outputFolder, fileName);
        resource.OutputUrl = new Aspose.Html.Url(outputPath);

        using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(stream, context);
        }

        File.AppendAllText(_manifestPath, outputPath + Environment.NewLine);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);
            string manifestPath = Path.Combine(outputFolder, "manifest.txt");

            var handler = new ManifestResourceHandler(outputFolder, manifestPath);
            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.HTMLSaveOptions();

            document.Save(handler, options);

            string mainHtmlPath = Path.Combine(outputFolder, "index.html");
            document.Save(mainHtmlPath);
            File.AppendAllText(manifestPath, mainHtmlPath + Environment.NewLine);

            Console.WriteLine("HTML saved. Manifest created at: " + manifestPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}