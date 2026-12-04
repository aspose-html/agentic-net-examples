// Convert an EPUB stream to a PNG image with ImageSaveOptions.PageSetup orientation set to landscape.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Image;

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
        // No action needed for in‑memory streams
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
            // Input EPUB file (replace with an existing file or create a minimal one)
            string epubPath = "sample.epub";
            // Ensure the input file exists; create a placeholder if necessary
            if (!File.Exists(epubPath))
            {
                // Create an empty EPUB file as a placeholder (real EPUB content required for meaningful output)
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Output directory for PNG pages
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Open EPUB stream
            using Stream epubStream = File.OpenRead(epubPath);

            // Configure image save options with landscape orientation
            ImageSaveOptions options = new ImageSaveOptions();
            // Landscape A4 size (842 x 595 points)
            options.PageSetup.AnyPage = new Page(new Size(842, 595), new Margin(0));

            // Provider to capture each generated page as a memory stream
            using MemoryStreamProvider provider = new MemoryStreamProvider();

            // Convert EPUB to images (one image per page)
            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

            // Save each generated page stream to a separate PNG file
            int pageIndex = 0;
            foreach (MemoryStream ms in provider.Streams)
            {
                ms.Position = 0;
                string outPath = Path.Combine(outputDir, $"page_{pageIndex}.png");
                using FileStream fileStream = File.Create(outPath);
                ms.CopyTo(fileStream);
                pageIndex++;
            }

            Console.WriteLine($"Conversion completed. {pageIndex} page(s) saved to '{outputDir}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}