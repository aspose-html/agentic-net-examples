// Add error handling to catch Converter.ConvertHTML exceptions and log conversion failures for diagnostics.

using System;
using System.IO;
using System.Threading;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // HTML to PDF conversion with error handling
                string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                string baseUri = "about:blank";
                string pdfOutput = "sample.pdf";
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                try
                {
                    Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, pdfOptions, pdfOutput);
                    Console.WriteLine($"HTML successfully converted to PDF: {pdfOutput}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during HTML to PDF conversion: {ex.Message}");
                }

                // MHTML to PDF conversion with retry logic
                string mhtmlPath = "sample.mhtml";
                string mhtmlPdfOutput = "sample_from_mhtml.pdf";

                // Create a minimal MHTML file if it does not exist
                if (!File.Exists(mhtmlPath))
                {
                    File.WriteAllText(mhtmlPath, "<html><body><p>Sample MHTML content</p></body></html>");
                }

                try
                {
                    ConvertMhtmlToPdfWithRetry(mhtmlPath, mhtmlPdfOutput, 3);
                    Console.WriteLine($"MHTML successfully converted to PDF: {mhtmlPdfOutput}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to convert MHTML after retries: {ex.Message}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error: {e.Message}");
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
                        Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    }
                    // Conversion succeeded
                    return;
                }
                catch (IOException ioEx)
                {
                    lastException = ioEx;
                    Console.WriteLine($"Attempt {attempt} failed with I/O error: {ioEx.Message}");
                }
                catch (UnauthorizedAccessException uaEx)
                {
                    lastException = uaEx;
                    Console.WriteLine($"Attempt {attempt} failed with access error: {uaEx.Message}");
                }

                // Wait before next retry
                Thread.Sleep(1000);
            }

            // All attempts failed; rethrow the last captured exception
            throw lastException ?? new Exception("Unknown error during MHTML to PDF conversion.");
        }
    }
}