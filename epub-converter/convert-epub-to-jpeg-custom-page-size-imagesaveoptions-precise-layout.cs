// Convert EPUB to JPEG while specifying a custom page size in ImageSaveOptions for precise layout.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input EPUB path and output JPEG path
            string inputPath = "sample.epub";
            string outputPath = "output.jpg";

            // Create a minimal EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                using (FileStream fs = new FileStream(inputPath, FileMode.Create, FileAccess.ReadWrite))
                using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Update, true))
                {
                    // mimetype (must be stored without compression)
                    ZipArchiveEntry mimetypeEntry = archive.CreateEntry("mimetype", CompressionLevel.NoCompression);
                    using (StreamWriter writer = new StreamWriter(mimetypeEntry.Open()))
                    {
                        writer.Write("application/epub+zip");
                    }

                    // META-INF/container.xml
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

                    // OEBPS/content.opf
                    ZipArchiveEntry contentOpfEntry = archive.CreateEntry("OEBPS/content.opf");
                    using (StreamWriter writer = new StreamWriter(contentOpfEntry.Open()))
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
                    ZipArchiveEntry chapterEntry = archive.CreateEntry("OEBPS/chapter1.xhtml");
                    using (StreamWriter writer = new StreamWriter(chapterEntry.Open()))
                    {
                        writer.Write(@"<?xml version=""1.0"" encoding=""utf-8""?>
<html xmlns=""http://www.w3.org/1999/xhtml"">
  <head>
    <title>Chapter 1</title>
  </head>
  <body>
    <h1>Hello, EPUB!</h1>
    <p>This is a minimal EPUB file for conversion.</p>
  </body>
</html>");
                    }
                }
            }

            // Open the EPUB file stream
            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            // Configure image save options with custom page size
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;

            // Define custom page size (e.g., 800x1200 pixels) with zero margins
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 1200),
                new Aspose.Html.Drawing.Margin(0, 0, 0, 0));
            options.PageSetup.AnyPage = page;

            // Convert EPUB to JPEG
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}