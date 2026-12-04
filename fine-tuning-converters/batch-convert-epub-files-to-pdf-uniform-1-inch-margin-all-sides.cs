// Batch convert EPUB files to PDF, applying a uniform 1‑inch margin on all sides for consistency.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "epubs";
            string outputDir = "pdfs";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            string[] epubFiles = Directory.GetFiles(inputDir, "*.epub");
            foreach (string epubPath in epubFiles)
            {
                using (FileStream stream = File.OpenRead(epubPath))
                {
                    var options = new Aspose.Html.Saving.PdfSaveOptions();

                    var page = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(0, 0),
                        new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(1))
                    );
                    options.PageSetup.AnyPage = page;

                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(epubPath) + ".pdf");

                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                    Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}