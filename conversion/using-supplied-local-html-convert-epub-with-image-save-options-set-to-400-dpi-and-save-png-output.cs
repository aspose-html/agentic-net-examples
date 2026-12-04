// Using supplied local HTML, use Converter.ConvertEPUB with ImageSaveOptions configured for 400 DPI resolution, then save PNG output.

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file (treated as EPUB source) and output PNG path
            string htmlPath = "sample.html";
            string outputPath = "output.png";

            // Configure image save options for PNG with 400 DPI resolution
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 400;
            options.VerticalResolution = 400;

            // Open the source file as a stream and perform EPUB to PNG conversion
            using (System.IO.Stream stream = System.IO.File.OpenRead(htmlPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}