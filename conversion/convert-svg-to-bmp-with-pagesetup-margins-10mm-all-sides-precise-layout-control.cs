// Convert SVG to BMP while configuring PageSetup margins to 10 mm on all sides for precise layout control.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output folders
            string inputFolder = "Input";
            string outputFolder = "Output";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a minimal SVG file if it does not exist
            string svgPath = Path.Combine(inputFolder, "sample.svg");
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Define output BMP path
            string bmpPath = Path.Combine(outputFolder, "sample.bmp");

            // Configure image save options for BMP format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);

            // Set page size (e.g., 800x600 pixels) and margins of 10 mm on all sides
            Size size = new Size(800, 600);
            Margin margin = new Margin(Unit.FromMillimeters(10));
            Page page = new Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, bmpPath);

            Console.WriteLine("SVG has been successfully converted to BMP at:");
            Console.WriteLine(bmpPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}