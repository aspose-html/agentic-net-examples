// Save supplied local HTML through a custom memory ResourceHandler and write a text report of each captured resource path and byte length.

using System;
using System.IO;
using System.Collections.Generic;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();

    public MyResourceHandler(string directory) : base(directory) { }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and CSS files
            string baseDir = Directory.GetCurrentDirectory();
            string htmlPath = Path.Combine(baseDir, "sample.html");
            string cssPath = Path.Combine(baseDir, "style.css");
            string resourceDir = Path.Combine(baseDir, "captured_resources");
            Directory.CreateDirectory(resourceDir);

            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");
            string htmlContent = "<html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Capture resources using custom handler
            var resourceHandler = new MyResourceHandler(resourceDir);
            document.Save(resourceHandler, new Aspose.Html.Saving.HTMLSaveOptions());

            // Write report of captured resources
            string reportPath = Path.Combine(baseDir, "resource_report.txt");
            using (var writer = new StreamWriter(reportPath, false))
            {
                writer.WriteLine("ResourcePath,ByteLength");
                foreach (var resource in resourceHandler.Resources)
                {
                    string path = resource.OutputUrl?.Href ?? string.Empty;
                    long length = 0;
                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        length = new FileInfo(path).Length;
                    }
                    writer.WriteLine($"{path},{length}");
                }
            }

            Console.WriteLine($"Resource report written to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}