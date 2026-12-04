// Save supplied local HTML and resources asynchronously with HTMLDocument.SaveAsync by passing FileSystemResourceHandler configured with a supplied local output folder.

using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static async Task Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputFolder = "output";

            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            if (!File.Exists(sourcePath))
            {
                string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(sourcePath, html, Encoding.UTF8);
            }

            HTMLDocument document = new HTMLDocument(sourcePath);
            FileSystemResourceHandler resourceHandler = new FileSystemResourceHandler(outputFolder);
            HTMLSaveOptions options = new HTMLSaveOptions();

            await document.SaveAsync(resourceHandler, options, CancellationToken.None);

            Console.WriteLine("HTML and resources saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}