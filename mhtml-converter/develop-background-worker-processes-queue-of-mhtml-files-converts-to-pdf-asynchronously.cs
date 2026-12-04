// Develop a background worker that processes a queue of MHTML files and converts each to PDF asynchronously.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string folderPath = "MhtmlFiles";
            ConvertMhtmlFilesInFolder(folderPath);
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
        }

        string[] mhtmlFiles = Directory.GetFiles(folderPath, "*.mhtml");
        var tasks = new List<Task>();

        foreach (string mhtmlPath in mhtmlFiles)
        {
            string outputPath = Path.ChangeExtension(mhtmlPath, ".pdf");
            Task task = Task.Run(() => ConvertMhtmlToPdfWithRetry(mhtmlPath, outputPath, 3));
            tasks.Add(task);
        }

        Task.WaitAll(tasks.ToArray());

        foreach (string mhtmlPath in mhtmlFiles)
        {
            string outputPath = Path.ChangeExtension(mhtmlPath, ".pdf");
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Converted: {Path.GetFileName(outputPath)}");
            }
        }
    }

    static void ConvertMhtmlToPdfWithRetry(string inputPath, string outputPath, int maxAttempts)
    {
        Exception lastException = null;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (FileStream stream = File.OpenRead(inputPath))
                {
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }
                return;
            }
            catch (IOException ex)
            {
                lastException = ex;
            }
            catch (UnauthorizedAccessException ex)
            {
                lastException = ex;
            }

            Thread.Sleep(1000);
        }

        throw lastException;
    }
}