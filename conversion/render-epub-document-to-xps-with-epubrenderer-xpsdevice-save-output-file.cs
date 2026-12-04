// Render an EPUB document to XPS using EpubRenderer together with XpsDevice and save the XPS output file.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = Path.Combine(Environment.CurrentDirectory, "sample.epub");
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.xps");

            // Create a minimal EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                using (var zip = new ZipArchive(File.Create(inputPath), ZipArchiveMode.Create, leaveOpen: false))
                {
                    var entry = zip.CreateEntry("mimetype");
                    using (var entryStream = entry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write("application/epub+zip");
                    }
                }
            }

            // Prepare XPS save options
            var options = new Aspose.Html.Saving.XpsSaveOptions();

            // Convert EPUB to XPS
            using (var epubStream = File.OpenRead(inputPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB has been converted to XPS successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}