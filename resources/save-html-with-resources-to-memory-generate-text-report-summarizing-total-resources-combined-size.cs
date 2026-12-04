// After saving HTML with resources to memory, generate a text report summarizing total resources and combined size.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving.ResourceHandlers;

class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var ms = new MemoryStream();
        resource.OutputUrl = new Aspose.Html.Url("memory://" + Guid.NewGuid().ToString());
        resource.Save(ms, context);
        ms.Position = 0;
        _streams.Add(ms);
    }

    public void Dispose()
    {
        foreach (var s in _streams) s.Dispose();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create a sample image file
            string imagePath = Path.Combine(outputDir, "sample.png");
            using (var bmp = new System.Drawing.Bitmap(1, 1))
            {
                bmp.SetPixel(0, 0, System.Drawing.Color.Red);
                bmp.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);
            }

            // Sample HTML content referencing the image
            string htmlContent = $"<html><body><h1>Test</h1><img src=\"{Path.GetFileName(imagePath)}\" /></body></html>";

            // Load HTML document with base URI pointing to the output directory
            string baseUri = new Uri(outputDir + Path.DirectorySeparatorChar).AbsoluteUri;
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri))
            {
                // Save HTML with resources to memory using custom handler
                var handler = new MemoryResourceHandler();
                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                document.Save(handler, saveOptions);

                // Generate report
                long totalSize = 0;
                foreach (var stream in handler.Streams)
                {
                    totalSize += stream.Length;
                }
                string report = $"Total resources: {handler.Streams.Count}{Environment.NewLine}Combined size (bytes): {totalSize}";
                string reportPath = Path.Combine(outputDir, "ResourceReport.txt");
                File.WriteAllText(reportPath, report);
            }

            Console.WriteLine("Processing completed. Check the Output folder for results.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}