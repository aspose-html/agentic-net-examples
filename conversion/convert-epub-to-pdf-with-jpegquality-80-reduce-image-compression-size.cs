// Convert EPUB to PDF with PdfSaveOptions.JpegQuality set to 80 to reduce image compression size.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputDir = "output";
            string outputPath = System.IO.Path.Combine(outputDir, "result.pdf");

            System.IO.Directory.CreateDirectory(outputDir);

            if (!System.IO.File.Exists(inputPath))
            {
                using (var createStream = new System.IO.FileStream(inputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                {
                    // Placeholder EPUB content (empty file)
                }
            }

            using (var epubStream = new System.IO.FileStream(inputPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                pdfOptions.JpegQuality = 80;

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("EPUB converted to PDF successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}