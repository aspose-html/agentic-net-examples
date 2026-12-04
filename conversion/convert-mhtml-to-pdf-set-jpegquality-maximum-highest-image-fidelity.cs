// Convert MHTML to PDF and set JpegQuality to maximum for highest image fidelity.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "result.pdf";

            // Ensure the input file exists; create a minimal placeholder if not.
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p>Sample MHTML content.</p></body></html>");
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.JpegQuality = 100; // Maximum image fidelity

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
            }

            Console.WriteLine($"Conversion completed successfully. PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}