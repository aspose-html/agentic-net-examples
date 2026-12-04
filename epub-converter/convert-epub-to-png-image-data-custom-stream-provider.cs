// Convert EPUB to PNG while returning the image data through a custom ICreateStreamProvider implementation.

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

    public System.Collections.Generic.IReadOnlyList<MemoryStream> Streams => _streams;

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
            // Input EPUB file path (replace with an actual file if needed)
            string epubPath = "sample.epub";

            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"Input file not found: {epubPath}");
                return;
            }

            // Open the EPUB file as a stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for PNG format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

                // Create the custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to images, each page will be written to a separate memory stream
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated image stream to a PNG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        MemoryStream ms = provider.Streams[i];
                        ms.Position = 0;
                        string outputPath = $"page_{i + 1}.png";
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            ms.CopyTo(fileStream);
                        }
                        Console.WriteLine($"Saved page {i + 1} to {outputPath}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}