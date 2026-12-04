// Convert SVG to BMP with ImageSaveOptions configured for Letter page size, 0.5 in margins, and 150 DPI resolution.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define source SVG path
            string sourcePath = "sample.svg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Configure image save options for BMP
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Set page size to Letter (8.5in x 11in) with 0.5in margins
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page();
            page.Size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromInches(8.5),
                Aspose.Html.Drawing.Unit.FromInches(11));
            page.Margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(0.5));
            options.PageSetup.AnyPage = page;

            // Define output BMP path
            string outputPath = "output.bmp";

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG successfully converted to BMP: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}