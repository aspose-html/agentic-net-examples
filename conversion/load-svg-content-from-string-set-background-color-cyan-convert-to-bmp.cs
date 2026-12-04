// Load SVG content from a string, set ImageSaveOptions.BackgroundColor to Cyan, and convert to BMP.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            string outputPath = "output.bmp";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.BackgroundColor = System.Drawing.Color.Cyan;

            Aspose.Html.Converters.Converter.ConvertSVG(svgContent, ".", options, outputPath);

            Console.WriteLine("SVG converted to BMP successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}