// Log detailed conversion progress and errors to a file for troubleshooting batch operations.

using System;
using System.IO;
using System.Diagnostics;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string extractDirectory = "InputHtml";
            string outputFolder = "OutputPdf";
            string logPath = "conversion.log";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Ensure log file exists
            using (var logWriter = new StreamWriter(logPath, true))
            {
                logWriter.WriteLine($"--- Conversion started at {DateTime.Now} ---");
                logWriter.Flush();

                string[] htmlFiles = Directory.GetFiles(extractDirectory, "*.html", SearchOption.AllDirectories);
                if (htmlFiles.Length == 0)
                    htmlFiles = Directory.GetFiles(extractDirectory, "*.htm", SearchOption.AllDirectories);
                if (htmlFiles.Length == 0)
                    throw new FileNotFoundException("No HTML file found after ZIP extraction.");

                Stopwatch conversionTimer = Stopwatch.StartNew();

                for (int i = 0; i < htmlFiles.Length; i++)
                {
                    string htmlPath = htmlFiles[i];
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".pdf");

                    try
                    {
                        logWriter.WriteLine($"[{i + 1}/{htmlFiles.Length}] Converting '{htmlPath}' to '{outputPath}'");
                        logWriter.Flush();

                        var pdfOptions = new PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, pdfOptions, outputPath);

                        logWriter.WriteLine($"[{i + 1}/{htmlFiles.Length}] Success");
                    }
                    catch (Exception ex)
                    {
                        logWriter.WriteLine($"[{i + 1}/{htmlFiles.Length}] Error: {ex.Message}");
                    }

                    logWriter.Flush();
                }

                conversionTimer.Stop();
                logWriter.WriteLine($"--- Conversion finished at {DateTime.Now} (Elapsed: {conversionTimer.Elapsed}) ---");
                logWriter.Flush();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}