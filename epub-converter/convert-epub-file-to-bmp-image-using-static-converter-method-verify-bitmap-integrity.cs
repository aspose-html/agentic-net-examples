// Convert an EPUB file to BMP image using the static Converter method and verify bitmap integrity.

using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.epub";
            string outputPath = "output.bmp";

            // Create a minimal EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                string tempDir = Path.Combine(Path.GetTempPath(), "SampleEpub");
                Directory.CreateDirectory(tempDir);

                // mimetype (must be uncompressed)
                string mimetypePath = Path.Combine(tempDir, "mimetype");
                File.WriteAllText(mimetypePath, "application/epub+zip");

                // META-INF/container.xml
                string metaInfDir = Path.Combine(tempDir, "META-INF");
                Directory.CreateDirectory(metaInfDir);
                string containerPath = Path.Combine(metaInfDir, "container.xml");
                File.WriteAllText(containerPath,
@"<?xml version=""1.0""?>
<container version=""1.0"" xmlns=""urn:oasis:names:tc:opendocument:xmlns:container"">
  <rootfiles>
    <rootfile full-path=""OEBPS/content.opf"" media-type=""application/oebps-package+xml""/>
  </rootfiles>
</container>");

                // OEBPS/content.opf
                string oebpsDir = Path.Combine(tempDir, "OEBPS");
                Directory.CreateDirectory(oebpsDir);
                string contentOpfPath = Path.Combine(oebpsDir, "content.opf");
                File.WriteAllText(contentOpfPath,
@"<?xml version=""1.0"" encoding=""utf-8""?>
<package xmlns=""http://www.idpf.org/2007/opf"" version=""3.0"" unique-identifier=""BookId"">
  <metadata xmlns:dc=""http://purl.org/dc/elements/1.1/"">
    <dc:identifier id=""BookId"">urn:uuid:12345</dc:identifier>
    <dc:title>Sample Book</dc:title>
  </metadata>
  <manifest>
    <item id=""chapter1"" href=""chapter1.xhtml"" media-type=""application/xhtml+xml""/>
  </manifest>
  <spine>
    <itemref idref=""chapter1""/>
  </spine>
</package>");

                // OEBPS/chapter1.xhtml
                string chapterPath = Path.Combine(oebpsDir, "chapter1.xhtml");
                File.WriteAllText(chapterPath,
@"<?xml version=""1.0"" encoding=""utf-8""?>
<html xmlns=""http://www.w3.org/1999/xhtml"">
  <head><title>Chapter 1</title></head>
  <body><h1>Hello EPUB</h1><p>This is a sample.</p></body>
</html>");

                // Create the EPUB (zip) file
                using (var zip = new ZipArchive(File.Open(inputPath, FileMode.Create), ZipArchiveMode.Create))
                {
                    // Add mimetype without compression
                    var mimetypeEntry = zip.CreateEntry("mimetype", CompressionLevel.NoCompression);
                    using (var entryStream = mimetypeEntry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write("application/epub+zip");
                    }

                    // Add all other files
                    foreach (string file in Directory.GetFiles(tempDir, "*", SearchOption.AllDirectories))
                    {
                        string relativePath = Path.GetRelativePath(tempDir, file).Replace("\\", "/");
                        if (relativePath.Equals("mimetype", StringComparison.OrdinalIgnoreCase))
                            continue; // already added

                        var entry = zip.CreateEntry(relativePath, CompressionLevel.Optimal);
                        using (var entryStream = entry.Open())
                        using (var fileStream = File.OpenRead(file))
                        {
                            fileStream.CopyTo(entryStream);
                        }
                    }
                }

                // Cleanup temporary directory
                Directory.Delete(tempDir, true);
            }

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for BMP
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(
                    Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                // Optional: set resolution or antialiasing if desired
                // options.HorizontalResolution = 300;
                // options.VerticalResolution = 300;
                // options.UseAntialiasing = true;

                // Convert EPUB to BMP
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Verify bitmap integrity
            using (Bitmap bmp = new Bitmap(outputPath))
            {
                if (bmp.Width > 0 && bmp.Height > 0)
                {
                    Console.WriteLine($"Conversion succeeded. Bitmap size: {bmp.Width}x{bmp.Height}.");
                }
                else
                {
                    Console.WriteLine("Conversion produced an empty bitmap.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}