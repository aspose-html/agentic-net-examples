// Generate separate PNG files for each EPUB page by configuring ImageSaveOptions to output one image per page.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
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
        // No action needed for in‑memory streams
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
            // Input EPUB file (ensure this file exists or create a minimal one beforehand)
            string inputPath = "sample.epub";
            // Output directory for PNG pages
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options (default format is PNG)
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

                // Provider that captures each page as a separate MemoryStream
                MemoryStreamProvider provider = new MemoryStreamProvider();

                // Convert EPUB to images, one image per page
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Save each generated page stream to a separate PNG file
                int pageIndex = 1;
                foreach (MemoryStream pageStream in provider.Streams)
                {
                    pageStream.Position = 0;
                    string outputPath = Path.Combine(outputDir, $"page_{pageIndex}.png");
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        pageStream.CopyTo(fileStream);
                    }
                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}