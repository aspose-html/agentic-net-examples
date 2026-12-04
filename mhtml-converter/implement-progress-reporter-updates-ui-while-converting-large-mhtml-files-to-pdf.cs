// Implement a progress reporter that updates the UI while converting large MHTML files to PDF.

using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            string folder = Path.Combine(Directory.GetCurrentDirectory(), "MhtmlFiles");
            ConvertMhtmlFilesInFolder(folder);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertMhtmlFilesInFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            // Create a minimal sample MHTML file if the folder is empty
            string samplePath = Path.Combine(folderPath, "sample.mhtml");
            File.WriteAllText(samplePath, "From: test@example.com\r\nSubject: Sample\r\n\r\n<html><body><p>Sample content</p></body></html>");
        }

        string[] files = Directory.GetFiles(folderPath, "*.mhtml");
        int total = files.Length;

        if (total == 0)
        {
            Console.WriteLine("No MHTML files found in the folder.");
            return;
        }

        for (int i = 0; i < total; i++)
        {
            string inputPath = files[i];
            string outputPath = Path.ChangeExtension(inputPath, ".pdf");
            Console.WriteLine($"[{i + 1}/{total}] Converting '{Path.GetFileName(inputPath)}' to PDF...");
            ConvertMhtmlToPdfWithRetry(inputPath, outputPath, 3);
            Console.WriteLine($"[{i + 1}/{total}] Converted to '{Path.GetFileName(outputPath)}'.");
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
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }
                return; // Success
            }
            catch (IOException ex)
            {
                lastException = ex;
                Console.WriteLine($"Attempt {attempt} failed (IO error): {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                lastException = ex;
                Console.WriteLine($"Attempt {attempt} failed (Access error): {ex.Message}");
            }

            Thread.Sleep(1000); // Wait before retrying
        }

        throw lastException ?? new Exception("Conversion failed without a captured exception.");
    }
}