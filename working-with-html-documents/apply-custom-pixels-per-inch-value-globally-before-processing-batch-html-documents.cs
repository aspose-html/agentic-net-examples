// Apply a custom PixelsPerInch value globally before processing a batch of HTML documents.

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
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Input HTML files (replace with actual file paths or create sample files)
            string[] inputs = new string[] { "input1.html", "input2.html" };

            // Custom PixelsPerInch (DPI) value to apply globally
            int customDpi = 300;

            for (int i = 0; i < inputs.Length; i++)
            {
                // Load HTML document
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputs[i], "about:blank"))
                {
                    // Configure image save options with custom DPI
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.HorizontalResolution = customDpi;
                    options.VerticalResolution = customDpi;

                    // Define output file path
                    string outputPath = Path.Combine(outputDir, $"output_{i}.jpg");

                    // Convert HTML to JPEG image
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}