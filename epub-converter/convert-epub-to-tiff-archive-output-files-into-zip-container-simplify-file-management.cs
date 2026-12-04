// Convert EPUB to TIFF and archive all output files into a ZIP container to simplify file management.

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using Aspose.Html.IO;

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
            // Input EPUB file (ensure this file exists or create a minimal one for the example)
            string epubPath = "sample.epub";
            if (!File.Exists(epubPath))
            {
                // Create a minimal empty EPUB file for demonstration purposes
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for TIFF
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff)
                {
                    Compression = Aspose.Html.Rendering.Image.Compression.None,
                    UseAntialiasing = true,
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    BackgroundColor = System.Drawing.Color.White
                };

                // Set page size (example: A4 at 96 DPI)
                int width = 794;   // pixels
                int height = 1123; // pixels
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(width, height),
                    new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                // Create custom stream provider to capture each page as a stream
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to TIFF pages using the provider
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Archive all generated TIFF streams into a ZIP file
                    string zipPath = "output.zip";
                    using (var zipArchive = new ZipArchive(File.Open(zipPath, FileMode.Create), ZipArchiveMode.Create))
                    {
                        int pageIndex = 1;
                        foreach (var ms in provider.Streams)
                        {
                            ms.Position = 0;
                            var entry = zipArchive.CreateEntry($"page{pageIndex}.tiff");
                            using (var entryStream = entry.Open())
                            {
                                ms.CopyTo(entryStream);
                            }
                            pageIndex++;
                        }
                    }

                    Console.WriteLine($"Conversion completed. ZIP archive created at: {Path.GetFullPath(zipPath)}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}