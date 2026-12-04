// Render each page of a multi-page EPUB to separate JPG files by configuring ImageSaveOptions.Format to ImageFormat.Jpeg.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams.AsReadOnly();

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

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (replace with an actual file path if needed)
            string inputPath = "sample.epub";
            // Output directory for JPG files
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            using Stream epubStream = File.OpenRead(inputPath);

            var options = new Aspose.Html.Saving.ImageSaveOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            var provider = new MemoryStreamProvider();

            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

            int pageIndex = 1;
            foreach (var ms in provider.Streams)
            {
                ms.Position = 0;
                string outputPath = Path.Combine(outputDir, $"page_{pageIndex}.jpg");
                using var fileStream = File.Create(outputPath);
                ms.CopyTo(fileStream);
                Console.WriteLine($"Saved page {pageIndex} to '{outputPath}'.");
                pageIndex++;
            }

            provider.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}