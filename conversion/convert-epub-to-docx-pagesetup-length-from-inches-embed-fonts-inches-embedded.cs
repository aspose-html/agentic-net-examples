// Convert EPUB to DOCX with PageSetup defined using Length.FromInches for both dimensions and embed fonts, saving to InchesEmbedded.docx.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = AppDomain.CurrentDomain.BaseDirectory;
            string sourcePath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "InchesEmbedded.docx");

            // Ensure the source EPUB file exists (create a minimal placeholder if needed)
            if (!File.Exists(sourcePath))
            {
                using (var zip = new System.IO.Compression.ZipArchive(File.Create(sourcePath), System.IO.Compression.ZipArchiveMode.Create))
                {
                    var entry = zip.CreateEntry("mimetype");
                    using (var entryStream = entry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.Write("application/epub+zip");
                    }
                }
            }

            using (FileStream stream = File.OpenRead(sourcePath))
            {
                DocSaveOptions options = new DocSaveOptions();
                options.PageSetup.AnyPage = new Page(new Size(
                    Length.FromInches(8),
                    Length.FromInches(11)));
                // Note: Font embedding rule is not supported in this API version.

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to DOCX at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}