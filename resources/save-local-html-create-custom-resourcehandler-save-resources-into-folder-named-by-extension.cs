// While saving supplied local HTML, create a custom ResourceHandler that saves each resource into a folder named after its file extension.

using System;
using System.IO;

public class ExtensionFolderResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _baseFolder;

    public ExtensionFolderResourceHandler(string baseFolder)
    {
        _baseFolder = baseFolder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string ext = resource.MimeType.SubType;
        if (string.IsNullOrEmpty(ext))
        {
            ext = "unknown";
        }

        string folder = Path.Combine(_baseFolder, ext);
        Directory.CreateDirectory(folder);

        string fileName = Guid.NewGuid().ToString() + "." + ext;
        string outputPath = Path.Combine(folder, fileName);

        var outputUrl = new Aspose.Html.Url(outputPath);
        resource.OutputUrl = outputUrl;

        using (var stream = File.OpenWrite(outputPath))
        {
            resource.Save(stream, context);
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";

            if (!File.Exists(inputPath))
            {
                string htmlContent = "<html><body><img src=\"sample.png\" /></body></html>";
                File.WriteAllText(inputPath, htmlContent);

                string imgPath = "sample.png";
                if (!File.Exists(imgPath))
                {
                    File.WriteAllBytes(imgPath, new byte[0]);
                }
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            string outputFolder = "output_resources";
            Directory.CreateDirectory(outputFolder);
            var handler = new ExtensionFolderResourceHandler(outputFolder);

            document.Save(handler, options);

            Console.WriteLine("HTML saved and resources stored under: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}