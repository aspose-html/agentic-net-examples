// Set ImageSaveOptions.UseAntialiasing to true for smoother output and render HTML to smoothRender.png.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "smoothRender.png";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.UseAntialiasing = true;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}