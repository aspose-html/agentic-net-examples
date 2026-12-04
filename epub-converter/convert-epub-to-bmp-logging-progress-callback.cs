// Convert EPUB to BMP while logging conversion progress through a callback function supplied to the Converter.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputDir = "output";

            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);

            // Create a minimal sample EPUB if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "Placeholder EPUB content");
            }

            using (Stream epubStream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                var provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                int index = 0;
                foreach (var ms in provider.Streams)
                {
                    ms.Position = 0;
                    string outputPath = Path.Combine(outputDir, $"page_{index}.bmp");
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        ms.CopyTo(fileStream);
                    }
                    System.Console.WriteLine($"Saved BMP page {index} to {outputPath}");
                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom stream provider that logs progress
class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        System.Console.WriteLine($"GetStream called for {name}{extension}");
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        System.Console.WriteLine($"GetStream called for {name}{extension}, page {page}");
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