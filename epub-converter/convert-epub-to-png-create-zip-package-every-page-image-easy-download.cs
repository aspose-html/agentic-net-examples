// Convert EPUB to PNG and create a ZIP package containing every page image for easy download.

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public Stream GetStream(string name, string extension, int page)
    {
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.epub";
            string outputZipPath = "pages.zip";

            using (Stream epubStream = File.OpenRead(inputPath))
            {
                ImageSaveOptions options = new ImageSaveOptions();
                MemoryStreamProvider provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                using (FileStream zipFileStream = File.Create(outputZipPath))
                {
                    using (ZipArchive archive = new ZipArchive(zipFileStream, ZipArchiveMode.Create))
                    {
                        int pageIndex = 1;
                        foreach (MemoryStream ms in provider.Streams)
                        {
                            ms.Position = 0;
                            ZipArchiveEntry entry = archive.CreateEntry($"page_{pageIndex}.png");
                            using (Stream entryStream = entry.Open())
                            {
                                ms.CopyTo(entryStream);
                            }
                            pageIndex++;
                        }
                    }
                }
            }

            Console.WriteLine("EPUB conversion to PNG and ZIP package completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}