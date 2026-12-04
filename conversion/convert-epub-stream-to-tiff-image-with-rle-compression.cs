// Convert an EPUB stream to a TIFF image with ImageSaveOptions.Compression set to Rle.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";
            // Ensure the sample file exists (create a minimal placeholder if needed)
            if (!File.Exists(epubPath))
            {
                // Create an empty file as placeholder (real EPUB content required for actual conversion)
                using (var placeholder = File.Create(epubPath)) { }
            }

            // Open EPUB stream
            System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath);

            // Configure image save options for TIFF with RLE compression
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.Rle;

            // Create custom stream provider to capture page images in memory
            MemoryStreamProvider provider = new MemoryStreamProvider();

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

            // Save each generated page stream to a separate TIFF file
            int pageIndex = 0;
            foreach (var pageStream in provider.Streams)
            {
                pageStream.Position = 0;
                string outputPath = $"output_page_{pageIndex}.tiff";
                using (System.IO.FileStream fileStream = System.IO.File.Create(outputPath))
                {
                    pageStream.CopyTo(fileStream);
                }
                pageIndex++;
            }

            // Cleanup
            provider.Dispose();
            epubStream.Dispose();

            Console.WriteLine("EPUB conversion to TIFF completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}