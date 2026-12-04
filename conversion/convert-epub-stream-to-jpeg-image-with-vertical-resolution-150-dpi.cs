// Convert an EPUB stream to a JPEG image with ImageSaveOptions.VerticalResolution set to 150 dpi.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Ensure the input file exists (for demonstration, create an empty file if missing)
            if (!File.Exists(inputPath))
            {
                using (File.Create(inputPath)) { }
            }

            // Open the EPUB stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for JPEG with 150 DPI vertical resolution
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
                options.VerticalResolution = 150;

                // Create a custom stream provider to capture generated images in memory
                MemoryStreamProvider provider = new MemoryStreamProvider();

                // Convert EPUB to images (one image per page)
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Save each generated image to a separate JPEG file
                int pageIndex = 0;
                foreach (MemoryStream imageStream in provider.Streams)
                {
                    imageStream.Position = 0;
                    string outputPath = $"page_{pageIndex}.jpg";
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        imageStream.CopyTo(fileStream);
                    }
                    Console.WriteLine($"Saved page {pageIndex} to {outputPath}");
                    pageIndex++;
                }

                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}