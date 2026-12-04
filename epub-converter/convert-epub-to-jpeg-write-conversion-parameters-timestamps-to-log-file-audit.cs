// Convert EPUB to JPEG and write conversion parameters and timestamps to a log file for auditing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            string epubPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");
            string logPath = System.IO.Path.Combine(outputDir, "conversion.log");

            using (System.IO.FileStream stream = System.IO.File.OpenRead(epubPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            string logEntry = $"{System.DateTime.UtcNow:u} - Converted EPUB '{epubPath}' to JPEG '{outputPath}'.";
            System.IO.File.AppendAllText(logPath, logEntry + System.Environment.NewLine);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}