// Convert HTML strings directly to JPEG images by invoking Converter.ConvertHTML with appropriate parameters.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<h1>Convert HTML to JPEG!</h1>";
                string baseUri = ".";
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.jpg");
                Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);
                Console.WriteLine("Image saved to: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}