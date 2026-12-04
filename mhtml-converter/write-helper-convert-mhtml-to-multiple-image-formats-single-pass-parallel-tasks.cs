// Write a helper that converts MHTML to multiple image formats in a single pass using parallel tasks.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample MHTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.mhtml");
            if (!File.Exists(inputPath))
            {
                string simpleHtml = "<html><body><h1>Hello MHTML</h1></body></html>";
                File.WriteAllText(inputPath, simpleHtml);
            }

            // Read MHTML content into memory once
            byte[] mhtmlData = File.ReadAllBytes(inputPath);

            // Ensure output directory exists
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Define target image formats
            var formats = new List<(string Ext, ImageFormat Format)>
            {
                ("png", ImageFormat.Png),
                ("jpeg", ImageFormat.Jpeg),
                ("bmp", ImageFormat.Bmp)
            };

            // Create and start parallel conversion tasks
            var tasks = new List<Task>();
            foreach (var (ext, imgFormat) in formats)
            {
                tasks.Add(Task.Run(() =>
                {
                    using (var stream = new MemoryStream(mhtmlData))
                    {
                        var options = new ImageSaveOptions();
                        options.Format = imgFormat;
                        options.UseAntialiasing = true;
                        options.HorizontalResolution = 96;
                        options.VerticalResolution = 96;

                        string outputPath = Path.Combine(outputDir, $"output.{ext}");
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    }
                }));
            }

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("MHTML conversion to multiple image formats completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}