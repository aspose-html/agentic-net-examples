// Perform one-line conversion of SVG to BMP using Converter.ConvertSVG with ImageSaveOptions disabling antialiasing.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String sourcePath = "sample.svg";
                System.String outputPath = "sample.bmp";
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = false;
                Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}