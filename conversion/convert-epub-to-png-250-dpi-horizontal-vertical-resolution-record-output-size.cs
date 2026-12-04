// Convert an EPUB to PNG with ImageSaveOptions configured for 250 DPI horizontal and vertical resolution, then record output size.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output paths
            string dataDir = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Data");
            System.IO.Directory.CreateDirectory(dataDir);
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputPath = System.IO.Path.Combine(dataDir, "output.png");

            // Create a minimal dummy EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                using (var fs = new System.IO.FileStream(inputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                {
                    // Write a minimal ZIP header (EPUB is a ZIP archive)
                    byte[] zipHeader = new byte[] { 80, 75, 5, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                    fs.Write(zipHeader, 0, zipHeader.Length);
                }
            }

            // Convert EPUB to PNG with 250 DPI resolution
            using (System.IO.Stream epubStream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 250;
                options.VerticalResolution = 250;

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Record output file size
            long fileSize = new System.IO.FileInfo(outputPath).Length;
            System.Console.WriteLine($"Conversion completed. Output file size: {fileSize} bytes.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}