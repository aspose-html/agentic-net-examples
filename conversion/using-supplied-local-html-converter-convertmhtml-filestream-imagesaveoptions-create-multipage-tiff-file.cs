// Using supplied local HTML, use Converter.ConvertMHTML with a FileStream and ImageSaveOptions to create a multi-page TIFF file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.tiff";

            if (!System.IO.File.Exists(sourcePath))
            {
                string minimalHtml = "<html><body><h1>Sample MHTML Content</h1></body></html>";
                System.IO.File.WriteAllText(sourcePath, minimalHtml);
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(sourcePath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed. TIFF saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}