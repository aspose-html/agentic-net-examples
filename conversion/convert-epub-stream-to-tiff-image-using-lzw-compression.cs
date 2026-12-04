// Convert an EPUB stream to a TIFF image using ImageSaveOptions.Compression set to LZW.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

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
        if (stream != null)
        {
            stream.Flush();
        }
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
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
            string inputPath = "sample.epub";
            string outputDir = "output";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // Open the EPUB file as a stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF with LZW compression
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;

                // Create a custom stream provider to capture each page as a MemoryStream
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to images (one image per page)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated image stream to a separate TIFF file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        var pageStream = provider.Streams[i];
                        pageStream.Position = 0;
                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.tiff");
                        using (FileStream file = File.Create(outputPath))
                        {
                            pageStream.CopyTo(file);
                        }
                    }
                }
            }

            Console.WriteLine("EPUB conversion to TIFF completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}