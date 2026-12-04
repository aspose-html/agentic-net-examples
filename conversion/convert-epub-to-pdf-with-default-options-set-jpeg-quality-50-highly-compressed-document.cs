// Convert EPUB to PDF with default options and set PdfSaveOptions.JpegQuality to 50 to create a highly compressed document.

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

            if (!System.IO.Directory.Exists(outputDir))
                System.IO.Directory.CreateDirectory(outputDir);

            if (!System.IO.File.Exists(inputPath))
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);

            using (System.IO.Stream stream = new System.IO.FileStream(inputPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.JpegQuality = 50;
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB converted to PDF successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}