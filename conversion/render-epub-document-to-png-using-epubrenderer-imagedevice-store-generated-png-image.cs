// Render an EPUB document to PNG using EpubRenderer and ImageDevice, then store the generated PNG image.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file path (replace with an existing file for real execution)
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string epubPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "output.png");

            // Open EPUB file stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB has been rendered to PNG at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}