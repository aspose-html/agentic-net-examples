// While saving supplied local HTML, create a custom ResourceHandler that writes each resource to a memory stream and then saves the stream to a file.

using System;

class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();
    private readonly string _outputDir;
    private int _counter = 0;

    public MemoryResourceHandler(string outputDir)
    {
        _outputDir = outputDir;
    }

    public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var ms = new System.IO.MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;
        _streams.Add(ms);

        string extension = System.IO.Path.GetExtension(resource.OriginalUrl?.Href ?? ".bin");
        string fileName = $"resource_{_counter}{extension}";
        _counter++;

        string outputPath = System.IO.Path.Combine(_outputDir, fileName);
        using (var fs = System.IO.File.Create(outputPath))
        {
            ms.CopyTo(fs);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);

            string baseDir = System.IO.Directory.GetCurrentDirectory();
            string htmlPath = System.IO.Path.Combine(baseDir, "sample.html");
            string cssPath = System.IO.Path.Combine(baseDir, "style.css");

            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");
            }

            if (!System.IO.File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(htmlPath, htmlContent);
            }

            using (var document = new Aspose.Html.HTMLDocument(htmlPath, "file:///" + baseDir.Replace('\\', '/') + "/"))
            {
                var handler = new MemoryResourceHandler(outputDir);
                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                document.Save(handler, saveOptions);
            }

            System.Console.WriteLine("HTML saved and resources extracted to: " + outputDir);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}