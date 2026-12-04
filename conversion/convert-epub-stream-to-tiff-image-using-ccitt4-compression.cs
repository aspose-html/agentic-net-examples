// Convert an EPUB stream to a TIFF image using ImageSaveOptions.Compression set to CCITT4.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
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
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }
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
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for TIFF with CCITT4 compression
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.CCITT4;

                // Create custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to TIFF images (one stream per page)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated page stream to a separate TIFF file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        Stream pageStream = provider.Streams[i];
                        pageStream.Position = 0;
                        string outputPath = $"output_page_{i + 1}.tiff";
                        using (FileStream file = File.Create(outputPath))
                        {
                            pageStream.CopyTo(file);
                        }
                        Console.WriteLine($"Saved page {i + 1} to {outputPath}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}