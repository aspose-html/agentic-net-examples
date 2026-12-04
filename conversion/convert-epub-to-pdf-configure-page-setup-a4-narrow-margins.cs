// Convert EPUB to PDF and configure PdfSaveOptions.PageSetup to use A4 paper size with narrow margins.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            // Ensure the input EPUB file exists; for demo purposes, create an empty placeholder if missing.
            if (!File.Exists(inputPath))
            {
                // Create a minimal empty file (real EPUB content is required for actual conversion).
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (Stream epubStream = File.OpenRead(inputPath))
            {
                var pdfOptions = new PdfSaveOptions();

                // A4 size in pixels (approx. 595 x 842) with narrow margins (36 pixels ≈ 0.5 inch).
                pdfOptions.PageSetup.AnyPage = new Page(
                    new Size(
                        Length.FromPixels(595),
                        Length.FromPixels(842)),
                    new Margin(
                        Length.FromPixels(36),
                        Length.FromPixels(36),
                        Length.FromPixels(36),
                        Length.FromPixels(36)));

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}