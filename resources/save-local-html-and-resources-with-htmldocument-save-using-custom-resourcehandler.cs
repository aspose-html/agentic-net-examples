// Save supplied local HTML and its resources with HTMLDocument.Save by passing a custom ResourceHandler directly to the save overload.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : ResourceHandler
{
    private readonly string _outputFolder;

    public MyResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
        Directory.CreateDirectory(_outputFolder);
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        string fileName = Path.GetFileName(resource.OriginalUrl.Pathname);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = Guid.NewGuid().ToString() + ".dat";
        }

        string outputPath = Path.Combine(_outputFolder, fileName);
        Url outputUrl = new Url(outputPath);
        resource.OutputUrl = outputUrl;

        using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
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
            string sourcePath = "sample.html";
            string stylePath = "style.css";
            string outputFolder = "saved_output";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            if (!File.Exists(stylePath))
            {
                File.WriteAllText(stylePath, "body { background-color: #f0f0f0; }");
            }

            HTMLDocument document = new HTMLDocument(sourcePath);
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            MyResourceHandler handler = new MyResourceHandler(outputFolder);
            document.Save(handler, options);

            Console.WriteLine("HTML document and its resources have been saved to: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}