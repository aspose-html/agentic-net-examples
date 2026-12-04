// Use a custom ResourceHandler to save CSS files into a "styles" subdirectory while saving the HTML document.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class CustomResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;
    private readonly string _mainFileName;

    public CustomResourceHandler(string outputFolder, string mainFileName)
    {
        _outputFolder = outputFolder;
        _mainFileName = mainFileName;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string originalPath = resource.OriginalUrl.Pathname ?? string.Empty;
        string extension = Path.GetExtension(originalPath).ToLowerInvariant();
        string outPath;

        if (extension == ".css")
        {
            string stylesDir = Path.Combine(_outputFolder, "styles");
            Directory.CreateDirectory(stylesDir);
            outPath = Path.Combine(stylesDir, Path.GetFileName(originalPath));
        }
        else if (extension == ".html")
        {
            outPath = Path.Combine(_outputFolder, _mainFileName);
        }
        else
        {
            outPath = Path.Combine(_outputFolder, Path.GetFileName(originalPath));
        }

        resource.OutputUrl = new Aspose.Html.Url(outPath);
        using (var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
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
            // Prepare sample files
            string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "sample");
            Directory.CreateDirectory(baseDir);

            string cssPath = Path.Combine(baseDir, "style.css");
            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");

            string htmlPath = Path.Combine(baseDir, "index.html");
            string htmlContent = "<html><head><link rel=\"stylesheet\" href=\"style.css\" /></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up output folder and custom resource handler
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);
            var handler = new CustomResourceHandler(outputDir, "output.html");

            // Save with custom handler
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(handler, options);

            Console.WriteLine("Document saved to: " + Path.Combine(outputDir, "output.html"));
            Console.WriteLine("CSS files saved to: " + Path.Combine(outputDir, "styles"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}