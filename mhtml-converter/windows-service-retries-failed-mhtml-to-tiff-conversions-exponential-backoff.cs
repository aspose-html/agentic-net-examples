// Develop a Windows service that retries failed MHTML to TIFF conversions using an exponential backoff strategy.

using System;
using System.IO;
using System.Threading;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.tiff";

            // Ensure a minimal MHTML file exists
            if (!File.Exists(inputPath))
            {
                string minimalMhtml = "From: <saved by Aspose.HTML>\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><p>Sample MHTML content.</p></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            ConvertMhtmlToTiffWithRetry(inputPath, outputPath, maxAttempts: 5, baseDelayMs: 500);
            Console.WriteLine("Conversion succeeded: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ConvertMhtmlToTiffWithRetry(string inputPath, string outputPath, int maxAttempts, int baseDelayMs)
    {
        Exception lastException = null;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (Stream stream = File.OpenRead(inputPath))
                {
                    ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                    // Optional configuration
                    options.UseAntialiasing = true;
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                // Success, exit the method
                return;
            }
            catch (IOException ioEx)
            {
                lastException = ioEx;
            }
            catch (UnauthorizedAccessException uaEx)
            {
                lastException = uaEx;
            }

            // If not the last attempt, wait with exponential backoff
            if (attempt < maxAttempts)
            {
                int delay = baseDelayMs * (int)Math.Pow(2, attempt - 1);
                Thread.Sleep(delay);
            }
        }

        // All attempts failed, rethrow the last exception
        throw lastException;
    }
}