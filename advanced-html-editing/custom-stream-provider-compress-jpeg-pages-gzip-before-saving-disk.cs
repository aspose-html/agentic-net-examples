// Implement a custom stream provider that compresses JPEG pages using GZip before saving to disk.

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
        // No disposal here; streams are kept for later use.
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
            // Create a minimal EPUB file for demonstration.
            string epubPath = "sample.epub";
            using (var zip = new ZipArchive(File.Open(epubPath, FileMode.Create), ZipArchiveMode.Create))
            {
                // mimetype (must be stored without compression)
                var mimetypeEntry = zip.CreateEntry("mimetype", CompressionLevel.NoCompression);
                using (var entryStream = mimetypeEntry.Open())
                using (var writer = new StreamWriter(entryStream))
                {
                    writer.Write("application/epub+zip");
                }

                // META-INF/container.xml
                var containerEntry = zip.CreateEntry("META-INF/container.xml");
                using (var entryStream = containerEntry.Open())
                using (var writer = new StreamWriter(entryStream))
                {
                    writer.Write(@"<?xml version=""1.0""?>
<container version=""1.0"" xmlns=""urn:oasis:names:tc:opendocument:xmlns:container"">
  <rootfiles>
    <rootfile full-path=""OEBPS/content.opf"" media-type=""application/oebps-package+xml""/>
  </rootfiles>
</container>");
                }

                // OEBPS/content.opf
                var opfEntry = zip.CreateEntry("OEBPS/content.opf");
                using (var entryStream = opfEntry.Open())
                using (var writer = new StreamWriter(entryStream))
                {
                    writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<package xmlns=""http://www.idpf.org/2007/opf"" version=""3.0"" unique-identifier=""BookId"">
  <metadata xmlns:dc=""http://purl.org/dc/elements/1.1/"">
    <dc:identifier id=""BookId"">urn:uuid:12345</dc:identifier>
    <dc:title>Sample EPUB</dc:title>
    <dc:language>en</dc:language>
  </metadata>
  <manifest>
    <item id=""chapter1"" href=""chapter1.html"" media-type=""application/xhtml+xml""/>
  </manifest>
  <spine>
    <itemref idref=""chapter1""/>
  </spine>
</package>");
                }

                // OEBPS/chapter1.html
                var htmlEntry = zip.CreateEntry("OEBPS/chapter1.html");
                using (var entryStream = htmlEntry.Open())
                using (var writer = new StreamWriter(entryStream))
                {
                    writer.Write(@"<!DOCTYPE html>
<html xmlns=""http://www.w3.org/1999/xhtml"">
<head><title>Page 1</title></head>
<body><h1>Hello, EPUB!</h1><p>This is a sample page.</p></body>
</html>");
                }
            }

            // Open the EPUB file as a stream.
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Set image save options for JPEG format.
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Create the custom stream provider.
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert EPUB pages to JPEG images, each page written to a memory stream.
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Create a ZIP archive to store compressed JPEG pages.
                    string zipPath = "compressed_pages.zip";
                    using (var zipArchive = new ZipArchive(File.Open(zipPath, FileMode.Create), ZipArchiveMode.Create))
                    {
                        for (int i = 0; i < provider.Streams.Count; i++)
                        {
                            var pageStream = provider.Streams[i];
                            pageStream.Position = 0;

                            // Compress the JPEG page using GZip.
                            using (var compressedStream = new MemoryStream())
                            {
                                using (var gzip = new GZipStream(compressedStream, CompressionMode.Compress, true))
                                {
                                    pageStream.CopyTo(gzip);
                                }

                                compressedStream.Position = 0;

                                // Add the compressed data as a .jpg.gz entry in the ZIP archive.
                                var entry = zipArchive.CreateEntry($"page_{i + 1}.jpg.gz", CompressionLevel.NoCompression);
                                using (var entryStream = entry.Open())
                                {
                                    compressedStream.CopyTo(entryStream);
                                }
                            }
                        }
                    }

                    Console.WriteLine("Conversion and compression completed successfully.");
                    Console.WriteLine($"Output ZIP file: {Path.GetFullPath("compressed_pages.zip")}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}