// Merge multiple EPUB files into a single DOCX document using EpubRenderer and DocDevice with custom page size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string outputDir = "Output";
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Paths to the EPUB files to be merged
            string[] epubFiles = new string[]
            {
                Path.Combine(dataDir, "book1.epub"),
                Path.Combine(dataDir, "book2.epub")
            };

            // Create placeholder EPUB files if they do not exist (for demo purposes)
            foreach (var path in epubFiles)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllBytes(path, new byte[0]);
                }
            }

            string savePath = Path.Combine(outputDir, "MergedDocument.docx");

            // Configure DOCX rendering options with a custom page size (8x11 inches)
            var docOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            docOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(11)));

            using (var device = new Aspose.Html.Rendering.Doc.DocDevice(docOptions, savePath))
            {
                var renderer = new Aspose.Html.Rendering.EpubRenderer();

                // Render each EPUB into the same DOCX device
                foreach (var epubPath in epubFiles)
                {
                    using (var stream = File.OpenRead(epubPath))
                    {
                        renderer.Render(device, stream);
                    }
                }
            }

            Console.WriteLine("EPUB files merged into DOCX successfully: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}