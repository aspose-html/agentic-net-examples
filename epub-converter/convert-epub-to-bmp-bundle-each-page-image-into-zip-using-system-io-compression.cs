// Convert EPUB to BMP and bundle each page image into a ZIP file using System.IO.Compression utilities.

using System;
using System.IO;
using System.IO.Compression;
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
            // Input EPUB file path (replace with an existing file or create a minimal one)
            string epubPath = "sample.epub";
            // Ensure the sample file exists; create an empty placeholder if not.
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Set image save options to BMP format
                var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                // Create custom stream provider to capture page images in memory
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to BMP images (one stream per page)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, imageOptions, provider);

                    // Create ZIP archive containing all BMP pages
                    string zipPath = "epub_pages.zip";
                    using (var zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
                    using (var zipArchive = new ZipArchive(zipStream, ZipArchiveMode.Create))
                    {
                        int pageIndex = 1;
                        foreach (var memoryStream in provider.Streams)
                        {
                            memoryStream.Position = 0;
                            var entry = zipArchive.CreateEntry($"page_{pageIndex}.bmp");
                            using (var entryStream = entry.Open())
                            {
                                memoryStream.CopyTo(entryStream);
                            }
                            pageIndex++;
                        }
                    }

                    Console.WriteLine($"EPUB converted to BMP images and packaged into '{zipPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}