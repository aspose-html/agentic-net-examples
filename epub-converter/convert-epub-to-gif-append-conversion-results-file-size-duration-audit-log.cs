// Convert EPUB to GIF and append conversion results, including file size and duration, to an audit log.

using System;
using System.IO;
using System.Diagnostics;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "input.epub";

            // Ensure input file exists (for demonstration, create an empty file if missing)
            if (!File.Exists(inputPath))
            {
                using (FileStream fs = File.Create(inputPath))
                {
                    // Empty placeholder EPUB file
                }
            }

            // Output directory and GIF file path
            string outputDir = "output";
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
            string outputPath = Path.Combine(outputDir, "output.gif");

            // Audit log file path
            string auditLogPath = "audit.log";

            // Start timing
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // Open EPUB stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for GIF
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Perform conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Stop timing
            stopwatch.Stop();

            // Get output file size
            long fileSize = new FileInfo(outputPath).Length;

            // Append conversion result to audit log
            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Converted '{inputPath}' to '{outputPath}'. Size: {fileSize} bytes. Duration: {stopwatch.Elapsed.TotalSeconds:F2} seconds.";
            File.AppendAllText(auditLogPath, logEntry + Environment.NewLine);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}