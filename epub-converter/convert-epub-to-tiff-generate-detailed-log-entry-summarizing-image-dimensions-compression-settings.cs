// Convert EPUB to TIFF and generate a detailed log entry summarizing image dimensions and compression settings.

using System;
using System.IO;
using System.Drawing;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output TIFF paths
            string inputPath = "sample.epub";
            string outputPath = "output.tiff";

            // Create a minimal EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                using (FileStream fs = new FileStream(inputPath, FileMode.Create, FileAccess.ReadWrite))
                using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Create, leaveOpen: false))
                {
                    // mimetype file (must be first and uncompressed)
                    ZipArchiveEntry mimetypeEntry = archive.CreateEntry("mimetype", CompressionLevel.NoCompression);
                    using (StreamWriter writer = new StreamWriter(mimetypeEntry.Open()))
                    {
                        writer.Write("application/epub+zip");
                    }

                    // Minimal container.xml
                    ZipArchiveEntry containerEntry = archive.CreateEntry("META-INF/container.xml");
                    using (StreamWriter writer = new StreamWriter(containerEntry.Open()))
                    {
                        writer.Write(@"<?xml version=""1.0""?>
<container version=""1.0"" xmlns=""urn:oasis:names:tc:opendocument:xmlns:container"">
  <rootfiles>
    <rootfile full-path=""OEBPS/content.opf"" media-type=""application/oebps-package+xml""/>
  </rootfiles>
</container>");
                    }

                    // Minimal content.opf
                    ZipArchiveEntry opfEntry = archive.CreateEntry("OEBPS/content.opf");
                    using (StreamWriter writer = new StreamWriter(opfEntry.Open()))
                    {
                        writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<package xmlns=""http://www.idpf.org/2007/opf"" version=""3.0"" unique-identifier=""BookId"">
  <metadata xmlns:dc=""http://purl.org/dc/elements/1.1/"">
    <dc:identifier id=""BookId"">urn:uuid:12345</dc:identifier>
    <dc:title>Sample Book</dc:title>
    <dc:language>en</dc:language>
  </metadata>
  <manifest>
    <item id=""chapter1"" href=""Text/chapter1.xhtml"" media-type=""application/xhtml+xml""/>
  </manifest>
  <spine>
    <itemref idref=""chapter1""/>
  </spine>
</package>");
                    }

                    // Minimal chapter1.xhtml
                    ZipArchiveEntry chapterEntry = archive.CreateEntry("OEBPS/Text/chapter1.xhtml");
                    using (StreamWriter writer = new StreamWriter(chapterEntry.Open()))
                    {
                        writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<html xmlns=""http://www.w3.org/1999/xhtml"">
  <head><title>Chapter 1</title></head>
  <body><h1>Chapter 1</h1><p>Hello, EPUB!</p></body>
</html>");
                    }
                }
            }

            // Open the EPUB file stream
            using (FileStream epubStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Configure image save options for TIFF
                var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff)
                {
                    Compression = Aspose.Html.Rendering.Image.Compression.None,
                    UseAntialiasing = true,
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    BackgroundColor = System.Drawing.Color.White
                };

                // Set page size and margins
                imageOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 1000),
                    new Aspose.Html.Drawing.Margin(10, 10, 10, 10));

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, imageOptions, outputPath);
            }

            // Load the generated TIFF to extract dimensions
            using (Image tiffImage = Image.FromFile(outputPath))
            {
                Console.WriteLine("Conversion succeeded.");
                Console.WriteLine("Output TIFF Path: {0}", outputPath);
                Console.WriteLine("Image Width: {0} px", tiffImage.Width);
                Console.WriteLine("Image Height: {0} px", tiffImage.Height);
                Console.WriteLine("Horizontal Resolution: {0} DPI", tiffImage.HorizontalResolution);
                Console.WriteLine("Vertical Resolution: {0} DPI", tiffImage.VerticalResolution);
                Console.WriteLine("Compression Setting: None (as configured)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during EPUB to TIFF conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}