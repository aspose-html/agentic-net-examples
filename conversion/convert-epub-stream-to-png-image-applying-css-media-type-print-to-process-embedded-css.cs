// Convert an EPUB stream to a PNG image while applying Css.MediaType set to Print to process embedded CSS.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";

            // Ensure the input file exists
            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"Input file not found: {epubPath}");
                return;
            }

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions();
                options.Css.MediaType = MediaType.Print;

                // Create custom stream provider to capture output images
                MemoryStreamProvider provider = new MemoryStreamProvider();

                // Convert EPUB to images (PNG by default)
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Save each generated image stream to a separate PNG file
                int index = 1;
                foreach (MemoryStream imageStream in provider.Streams)
                {
                    imageStream.Position = 0;
                    string outputPath = $"output_page_{index}.png";
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        imageStream.CopyTo(fileStream);
                    }
                    Console.WriteLine($"Saved page {index} to {outputPath}");
                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom implementation of ICreateStreamProvider for in‑memory output
class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; streams are retained for later use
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