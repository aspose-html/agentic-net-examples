// Using supplied local HTML, implement a custom ICreateStreamProvider that writes each page to a uniquely named JPEG file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed; streams are kept for later use.
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
        {
            ms.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Page 1</h1><p>This is the first page.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output_images");
            Directory.CreateDirectory(outputDir);

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create custom stream provider
            using (var provider = new MemoryStreamProvider())
            {
                // Convert HTML to images using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Save each generated image stream to a uniquely named JPEG file
                for (int i = 0; i < provider.Streams.Count; i++)
                {
                    var stream = provider.Streams[i];
                    stream.Position = 0;
                    string outputPath = Path.Combine(outputDir, $"page_{i + 1}.jpg");
                    using (var fileStream = File.Create(outputPath))
                    {
                        stream.CopyTo(fileStream);
                    }
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}