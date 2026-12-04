// Handle conversion exceptions by wrapping Converter.ConvertSVG calls in try‑catch blocks and logging errors.

using System;
using System.IO;
using System.Threading;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Example: Convert MHTML to PDF with retry logic
            string mhtmlPath = "sample.mhtml";
            string pdfOutputPath = "output.pdf";
            ConvertMhtmlToPdfWithRetry(mhtmlPath, pdfOutputPath, 3);

            // Example: Convert SVG to PDF with exception handling
            string svgPath = "sample.svg";
            string svgPdfOutput = "svg_output.pdf";
            try
            {
                var pdfOptions = new PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, pdfOptions, svgPdfOutput);
                Console.WriteLine($"SVG converted successfully to '{svgPdfOutput}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting SVG: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unhandled error: {ex.Message}");
        }
    }

    static void ConvertMhtmlToPdfWithRetry(string inputPath, string outputPath, int maxAttempts)
    {
        Exception lastException = null;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (Stream stream = File.OpenRead(inputPath))
                {
                    var pdfOptions = new PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
                }
                Console.WriteLine($"MHTML converted successfully to '{outputPath}' on attempt {attempt}.");
                return;
            }
            catch (IOException ioEx)
            {
                lastException = ioEx;
                Console.WriteLine($"IO error on attempt {attempt}: {ioEx.Message}");
            }
            catch (UnauthorizedAccessException uaEx)
            {
                lastException = uaEx;
                Console.WriteLine($"Access error on attempt {attempt}: {uaEx.Message}");
            }
            Thread.Sleep(1000);
        }
        throw lastException ?? new Exception("Conversion failed without captured exception.");
    }
}