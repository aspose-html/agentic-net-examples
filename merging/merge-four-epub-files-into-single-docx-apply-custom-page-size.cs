// Merge four EPUB files into a single DOCX document, applying custom page size via DocRenderingOptions.PageSetup.AnyPage.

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

            string[] epubFiles = new string[]
            {
                Path.Combine(dataDir, "book1.epub"),
                Path.Combine(dataDir, "book2.epub"),
                Path.Combine(dataDir, "book3.epub"),
                Path.Combine(dataDir, "book4.epub")
            };

            // Create placeholder EPUB files if they do not exist
            foreach (var path in epubFiles)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllBytes(path, new byte[0]);
                }
            }

            string outputPath = Path.Combine(outputDir, "Merged.docx");

            var renderingOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            renderingOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(11)));

            using (var device = new Aspose.Html.Rendering.Doc.DocDevice(renderingOptions, outputPath))
            using (var renderer = new Aspose.Html.Rendering.EpubRenderer())
            {
                foreach (var epubPath in epubFiles)
                {
                    using (var stream = File.OpenRead(epubPath))
                    {
                        renderer.Render(device, stream);
                    }
                }
            }

            Console.WriteLine("Merged EPUB files saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}