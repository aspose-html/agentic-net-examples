// Convert an EPUB stream to a TIFF image with ImageSaveOptions.PageSetup margins customized.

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
            // Input EPUB file path (replace with an existing file if needed)
            string inputPath = "sample.epub";
            // Ensure the sample file exists; create a minimal placeholder if not
            if (!File.Exists(inputPath))
            {
                using (var placeholder = File.Create(inputPath))
                {
                    // Write minimal EPUB header (just for demonstration; real EPUB required for actual conversion)
                    byte[] header = System.Text.Encoding.UTF8.GetBytes("PK\u0003\u0004");
                    placeholder.Write(header, 0, header.Length);
                }
            }

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF with custom page margins
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                // Example page size (width x height in pixels)
                int pageWidth = 800;
                int pageHeight = 1000;
                // Uniform margin of 0.5 inches on all sides
                var margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5f));
                var page = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(pageWidth, pageHeight), margin);
                options.PageSetup.AnyPage = page;

                // Create custom stream provider to capture each page as a memory stream
                using (var provider = new MemoryStreamProvider())
                {
                    // Perform conversion
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated page stream to a separate TIFF file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        var memoryStream = provider.Streams[i];
                        memoryStream.Position = 0;
                        string outputFile = $"page_{i + 1}.tiff";
                        using (var fileStream = File.Create(outputFile))
                        {
                            memoryStream.CopyTo(fileStream);
                        }
                        Console.WriteLine($"Saved page {i + 1} to '{outputFile}'.");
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