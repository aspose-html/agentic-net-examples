// Log conversion parameters, including source path, target format, and duration, to a JSON file.

using System;
using System.IO;
using System.Diagnostics;
using System.Text.Json;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.html";
            string outputPath = "output.pdf";
            string logPath = "conversion_log.json";

            // Ensure a minimal HTML file exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Start conversion timer
            Stopwatch conversionTimer = Stopwatch.StartNew();

            // Perform HTML to PDF conversion
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, new PdfSaveOptions(), outputPath);

            // Stop timer
            conversionTimer.Stop();

            // Prepare log data
            var logData = new
            {
                SourcePath = sourcePath,
                TargetFormat = "PDF",
                DurationSeconds = conversionTimer.Elapsed.TotalSeconds
            };

            // Serialize to JSON and write to file
            string json = JsonSerializer.Serialize(logData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(logPath, json);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Log written to: {logPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}