// Convert each page of an EPUB to separate JPEG files by specifying page range in ImageSaveOptions.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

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
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path (replace with an existing file if needed)
            string epubPath = "sample.epub";

            // Ensure the input file exists
            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"Input file not found: {epubPath}");
                return;
            }

            // Open the EPUB file as a stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for JPEG output
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;
                options.BackgroundColor = System.Drawing.Color.White;

                // Create a custom stream provider to capture each page as a separate stream
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to JPEG images, each page will be written to a separate stream
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated page stream to a separate JPEG file
                    int pageIndex = 1;
                    foreach (MemoryStream pageStream in provider.Streams)
                    {
                        pageStream.Position = 0;
                        string outputFile = $"page_{pageIndex}.jpg";
                        using (FileStream fileStream = File.Create(outputFile))
                        {
                            pageStream.CopyTo(fileStream);
                        }
                        Console.WriteLine($"Saved page {pageIndex} to {outputFile}");
                        pageIndex++;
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