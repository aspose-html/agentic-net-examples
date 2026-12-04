// Compare file sizes of PNG and JPEG outputs generated from the same HTML source to evaluate compression.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This is a sample paragraph for image conversion.</p></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Define output image paths
            string pngPath = Path.Combine(Path.GetTempPath(), "output.png");
            string jpegPath = Path.Combine(Path.GetTempPath(), "output.jpg");

            // PNG conversion
            ImageSaveOptions pngOptions = new ImageSaveOptions(ImageFormat.Png);
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, pngOptions, pngPath);

            // JPEG conversion
            ImageSaveOptions jpegOptions = new ImageSaveOptions(ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, jpegOptions, jpegPath);

            // Get file sizes
            long pngSize = new FileInfo(pngPath).Length;
            long jpegSize = new FileInfo(jpegPath).Length;

            // Compare sizes
            if (pngSize > jpegSize)
            {
                Console.WriteLine("PNG file is larger than JPEG file.");
            }
            else if (pngSize < jpegSize)
            {
                Console.WriteLine("JPEG file is larger than PNG file.");
            }
            else
            {
                Console.WriteLine("PNG and JPEG files have the same size.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}