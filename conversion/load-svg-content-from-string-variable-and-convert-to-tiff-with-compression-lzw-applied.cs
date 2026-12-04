// Load SVG content from a string variable and convert to TIFF with Compression.LZW applied.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = @"<svg width='100' height='100' xmlns='http://www.w3.org/2000/svg'><rect width='100' height='100' fill='red'/></svg>";
            string outputPath = "output.tiff";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;

            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, ".", options, outputPath);

            Console.WriteLine($"SVG has been converted to TIFF at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}