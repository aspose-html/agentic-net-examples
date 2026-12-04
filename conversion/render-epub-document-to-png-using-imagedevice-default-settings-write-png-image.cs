// Render an EPUB document to PNG using ImageDevice with default settings and write the PNG image file.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string epubPath = Path.Combine(dataDir, "sample.epub");

            if (!File.Exists(epubPath))
            {
                using (FileStream fs = new FileStream(epubPath, FileMode.Create))
                using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
                {
                    var mimetypeEntry = zip.CreateEntry("mimetype", CompressionLevel.NoCompression);
                    using (var entryStream = mimetypeEntry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write("application/epub+zip");
                    }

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

                    var opfEntry = zip.CreateEntry("OEBPS/content.opf");
                    using (var entryStream = opfEntry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<package xmlns=""http://www.idpf.org/2007/opf"" version=""3.0"" unique-identifier=""BookId"">
  <metadata xmlns:dc=""http://purl.org/dc/elements/1.1/"">
    <dc:identifier id=""BookId"">urn:uuid:12345</dc:identifier>
    <dc:title>Sample Book</dc:title>
    <dc:language>en</dc:language>
  </metadata>
  <manifest>
    <item id=""chapter1"" href=""chapter1.xhtml"" media-type=""application/xhtml+xml""/>
  </manifest>
  <spine>
    <itemref idref=""chapter1""/>
  </spine>
</package>");
                    }

                    var chapterEntry = zip.CreateEntry("OEBPS/chapter1.xhtml");
                    using (var entryStream = chapterEntry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<!DOCTYPE html>
<html xmlns=""http://www.w3.org/1999/xhtml"">
<head><title>Chapter 1</title></head>
<body><h1>Hello EPUB</h1><p>This is a sample page.</p></body>
</html>");
                    }
                }
            }

            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                string outputPath = Path.Combine(dataDir, "output.png");
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
                Console.WriteLine($"EPUB converted to PNG: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}