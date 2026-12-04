// Batch convert HTML files to images, specifying DPI and output format for each conversion.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output_images");
            Directory.CreateDirectory(outputDir);

            // Input files
            string[] inputs = new string[] { "sample1.html", "sample2.html" };
            // Desired output formats for each file
            ImageFormat[] formats = new ImageFormat[] { ImageFormat.Jpeg, ImageFormat.Png };
            // Desired DPI for each file
            int[] dpis = new int[] { 150, 300 };

            for (int i = 0; i < inputs.Length; i++)
            {
                string inputPath = inputs[i];

                // Ensure sample input file exists
                if (!File.Exists(inputPath))
                {
                    File.WriteAllText(inputPath, "<html><body><h1>Sample " + (i + 1) + "</h1></body></html>");
                }

                using (var document = new HTMLDocument(inputPath, Directory.GetCurrentDirectory()))
                {
                    // Configure image options
                    var options = new ImageSaveOptions(formats[i]);
                    options.HorizontalResolution = dpis[i];
                    options.VerticalResolution = dpis[i];

                    string extension = formats[i] == ImageFormat.Jpeg ? ".jpg" : ".png";
                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + extension);

                    // Convert HTML to image
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}