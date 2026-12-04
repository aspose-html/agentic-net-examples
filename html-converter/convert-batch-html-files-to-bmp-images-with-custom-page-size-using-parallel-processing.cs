// Convert a batch of HTML files to BMP images with custom page size using parallel processing.

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output directories
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputHtml");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "OutputBmp");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create sample HTML files if none exist
            string[] existingFiles = Directory.GetFiles(inputFolder, "*.html");
            if (existingFiles.Length == 0)
            {
                for (int i = 1; i <= 2; i++)
                {
                    string samplePath = Path.Combine(inputFolder, $"sample{i}.html");
                    File.WriteAllText(samplePath, $"<html><body><h1>Sample {i}</h1><p>This is a test.</p></body></html>");
                }
            }

            // Get all HTML files to process
            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");

            // Process files in parallel
            Parallel.ForEach(htmlFiles, htmlPath =>
            {
                using (var document = new HTMLDocument(htmlPath))
                {
                    var options = new ImageSaveOptions(ImageFormat.Bmp);
                    options.UseAntialiasing = false;
                    options.HorizontalResolution = 96;
                    options.VerticalResolution = 96;
                    options.BackgroundColor = System.Drawing.Color.Beige;
                    // Custom page size (800x600) with zero margins
                    options.PageSetup.AnyPage = new Page(new Size(800, 600), new Margin(0));

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".bmp");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            });

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}