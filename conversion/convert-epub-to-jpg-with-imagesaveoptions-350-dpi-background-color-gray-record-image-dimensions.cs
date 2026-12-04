// Convert an EPUB to JPG with ImageSaveOptions configured for 350 DPI and background color gray, then record image dimensions.

using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Create a minimal EPUB file if it does not exist
            string epubPath = Path.Combine(dataDir, "sample.epub");
            if (!File.Exists(epubPath))
            {
                using (FileStream fs = new FileStream(epubPath, FileMode.Create))
                using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
                {
                    // mimetype file (must be first and uncompressed)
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
                    var contentOpfEntry = zip.CreateEntry("OEBPS/content.opf");
                    using (var entryStream = contentOpfEntry.Open())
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
    <item id=""chapter1"" href=""chapter1.xhtml"" media-type=""application/xhtml+xml""/>
  </manifest>
  <spine>
    <itemref idref=""chapter1""/>
  </spine>
</package>");
                    }

                    // OEBPS/chapter1.xhtml
                    var chapterEntry = zip.CreateEntry("OEBPS/chapter1.xhtml");
                    using (var entryStream = chapterEntry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<html xmlns=""http://www.w3.org/1999/xhtml"">
  <head><title>Chapter 1</title></head>
  <body><h1>Hello EPUB</h1><p>This is a sample page.</p></body>
</html>");
                    }
                }
            }

            // Open EPUB stream
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 350;
                options.VerticalResolution = 350;
                options.BackgroundColor = System.Drawing.Color.Gray;

                // Output JPEG path
                string outputPath = Path.Combine(outputDir, "output.jpg");

                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);

                // Load the generated image to get dimensions
                using (Image img = Image.FromFile(outputPath))
                {
                    Console.WriteLine($"Image dimensions: {img.Width}x{img.Height} pixels");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}