// Wrap each ConvertHTML call in a try‑catch block to handle conversion errors and log details.

using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content conversion to MHTML
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string baseUri = "about:blank";
            string mhtmlOutputPath = "output.mhtml";

            var mhtmlOptions = new Aspose.Html.Saving.MHTMLSaveOptions();

            try
            {
                Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, mhtmlOptions, mhtmlOutputPath);
                Console.WriteLine($"MHTML conversion succeeded: {mhtmlOutputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MHTML conversion failed: {ex.Message}");
            }

            // Convert the generated MHTML to PDF with retry logic
            string pdfOutputPath = "output.pdf";
            ConvertMhtmlToPdfWithRetry(mhtmlOutputPath, pdfOutputPath, maxAttempts: 3);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    static void ConvertMhtmlToPdfWithRetry(string inputPath, string outputPath, int maxAttempts)
    {
        Exception lastException = null;
        bool success = false;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (Stream stream = File.OpenRead(inputPath))
                {
                    var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
                }

                Console.WriteLine($"PDF conversion succeeded on attempt {attempt}: {outputPath}");
                success = true;
                break;
            }
            catch (IOException ex)
            {
                lastException = ex;
                Console.WriteLine($"Attempt {attempt} failed with I/O error: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                lastException = ex;
                Console.WriteLine($"Attempt {attempt} failed with access error: {ex.Message}");
            }

            // Wait before next retry
            Thread.Sleep(1000);
        }

        if (!success && lastException != null)
        {
            throw lastException;
        }
    }
}