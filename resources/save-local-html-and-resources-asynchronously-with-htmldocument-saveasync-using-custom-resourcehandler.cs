// Save supplied local HTML and its resources asynchronously with HTMLDocument.SaveAsync by passing a custom ResourceHandler directly to the save overload.

using System;
using System.IO;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _sourcePath;
    private readonly string _outputPath;

    public MyResourceHandler(string sourcePath, string outputPath)
    {
        _sourcePath = sourcePath;
        _outputPath = outputPath;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string targetPath;
        if (resource.OriginalUrl != null && string.Equals(resource.OriginalUrl.Pathname, _sourcePath, StringComparison.OrdinalIgnoreCase))
        {
            targetPath = _outputPath;
        }
        else
        {
            string resourcesDir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(_outputPath), "resources");
            System.IO.Directory.CreateDirectory(resourcesDir);
            string fileName = System.IO.Path.GetFileName(resource.OriginalUrl?.Pathname ?? "resource");
            targetPath = System.IO.Path.Combine(resourcesDir, fileName);
        }

        resource.OutputUrl = new Aspose.Html.Url(targetPath);
        using (FileStream stream = File.OpenWrite(targetPath))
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
            string sourcePath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            MyResourceHandler handler = new MyResourceHandler(sourcePath, outputPath);

            document.SaveAsync(handler, options, CancellationToken.None).GetAwaiter().GetResult();

            Console.WriteLine("HTML saved asynchronously with resources to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}