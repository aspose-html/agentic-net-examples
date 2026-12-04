// Export an EPUB chapter to PNG, ensuring each page is saved as a separate image file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

public class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; streams are kept for later use.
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

public class Program
{
    public static void Main()
    {
        try
        {
            // Define input EPUB file and output directory
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.epub");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output_images");
            Directory.CreateDirectory(outputDir);

            // Open EPUB file stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Set image save options (PNG is default)
                ImageSaveOptions options = new ImageSaveOptions();

                // Create custom stream provider to capture each page
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to images, each page written to a separate stream
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each captured stream as a PNG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        MemoryStream pageStream = provider.Streams[i];
                        pageStream.Position = 0;
                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.png");
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            pageStream.CopyTo(fileStream);
                        }
                        Console.WriteLine($"Saved page {i + 1} to '{outputPath}'.");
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