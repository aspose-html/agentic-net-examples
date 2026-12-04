// Convert EPUB to JPEG and compress all generated images into a single ZIP archive for distribution.

using System;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        // No action needed; streams are kept for later use.
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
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
            string inputEpubPath = "sample.epub";
            string outputZipPath = "output.zip";

            using (Stream epubStream = File.OpenRead(inputEpubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                var provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                using (FileStream zipFileStream = new FileStream(outputZipPath, FileMode.Create))
                using (ZipArchive zipArchive = new ZipArchive(zipFileStream, ZipArchiveMode.Create))
                {
                    int pageIndex = 1;
                    foreach (var memoryStream in provider.Streams)
                    {
                        memoryStream.Position = 0;
                        ZipArchiveEntry entry = zipArchive.CreateEntry($"page{pageIndex}.jpg");
                        using (Stream entryStream = entry.Open())
                        {
                            memoryStream.CopyTo(entryStream);
                        }
                        pageIndex++;
                    }
                }

                provider.Dispose();
            }

            Console.WriteLine($"EPUB conversion completed. Images zipped to: {outputZipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}