// Log conversion duration and output file path using a structured logger after each MHTML conversion.

using System;
using System.IO;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        try
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "MhtmlSamples");
            // Ensure the folder exists; create a sample file if none are present
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Create a minimal sample MHTML file if the folder is empty
            string[] existingFiles = Directory.GetFiles(folderPath, "*.mhtml");
            if (existingFiles.Length == 0)
            {
                string samplePath = Path.Combine(folderPath, "sample.mhtml");
                File.WriteAllText(samplePath, "<html><body><p>Sample MHTML content</p></body></html>");
            }

            ConvertMhtmlFilesInFolder(folderPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertMhtmlFilesInFolder(string folderPath)
    {
        string[] mhtmlFiles = Directory.GetFiles(folderPath, "*.mhtml");
        foreach (string mhtmlPath in mhtmlFiles)
        {
            try
            {
                string outputPath = Path.ChangeExtension(mhtmlPath, ".pdf");
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                var stopwatch = Stopwatch.StartNew();
                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }
                stopwatch.Stop();

                // Structured log (JSON-like)
                Console.WriteLine($"{{\"outputPath\":\"{outputPath}\",\"durationMs\":{stopwatch.ElapsedMilliseconds}}}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to convert '{mhtmlPath}': {ex.Message}");
            }
        }
    }
}