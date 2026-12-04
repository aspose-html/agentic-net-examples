// While saving supplied local HTML, create a subclass overriding HandleResource to rename image files before writing them.

using System;
using System.IO;

class ImageRenamingResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public ImageRenamingResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        try
        {
            string originalFileName = Path.GetFileName(resource.OriginalUrl.Href);
            string newFileName;

            if (resource.MimeType.Type == "image")
            {
                newFileName = "renamed_" + originalFileName;
            }
            else
            {
                newFileName = originalFileName;
            }

            string outputPath = Path.Combine(_outputFolder, newFileName);
            var outputUrl = new Aspose.Html.Url(outputPath);
            resource.OutputUrl = outputUrl;

            using (FileStream fs = File.Create(outputPath))
            {
                resource.Save(fs, context);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error handling resource: " + ex.Message);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string currentDir = Directory.GetCurrentDirectory();
            string inputHtmlPath = Path.Combine(currentDir, "sample.html");
            string sampleImagePath = Path.Combine(currentDir, "image.png");

            if (!File.Exists(inputHtmlPath))
            {
                // Create a simple PNG placeholder (empty file for demo)
                if (!File.Exists(sampleImagePath))
                {
                    using (FileStream imgFs = File.Create(sampleImagePath))
                    {
                        // Write minimal PNG header bytes to make it a valid PNG
                        byte[] pngHeader = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
                        imgFs.Write(pngHeader, 0, pngHeader.Length);
                    }
                }

                string htmlContent = "<!DOCTYPE html><html><body><h1>Sample</h1><img src=\"image.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(inputHtmlPath, htmlContent);
            }

            // Prepare output folder
            string outputFolder = Path.Combine(currentDir, "output");
            Directory.CreateDirectory(outputFolder);

            // Create custom resource handler
            var handler = new ImageRenamingResourceHandler(outputFolder);

            // Load HTML document and save with custom handler
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);
            }

            Console.WriteLine("Conversion completed. Files saved to: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}