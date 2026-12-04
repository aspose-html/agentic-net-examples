// Convert HTML to BMP and log conversion parameters like DPI, page size, and compression.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Define output BMP file path
            string outputPath = "output.bmp";

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure image save options for BMP
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = false;
            options.HorizontalResolution = 300; // DPI X
            options.VerticalResolution = 300;   // DPI Y
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.BackgroundColor = System.Drawing.Color.White;

            // Set page size (width x height in pixels)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 600),
                new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            // Log conversion parameters
            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"DPI (Horizontal x Vertical): {options.HorizontalResolution} x {options.VerticalResolution}");
            Console.WriteLine($"Page size (Width x Height): {options.PageSetup.AnyPage.Size.Width} x {options.PageSetup.AnyPage.Size.Height}");
            Console.WriteLine($"Compression: {options.Compression}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}