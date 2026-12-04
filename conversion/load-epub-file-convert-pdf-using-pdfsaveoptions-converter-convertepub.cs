// Load an EPUB file and convert it to PDF using PdfSaveOptions via Converter.ConvertEPUB.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            if (!System.IO.File.Exists(inputPath))
            {
                // Create an empty placeholder EPUB file
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                string outputDir = "output";
                System.IO.Directory.CreateDirectory(outputDir);
                string outputPath = System.IO.Path.Combine(outputDir, "result.pdf");

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

                System.Console.WriteLine($"EPUB has been converted to PDF at: {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}