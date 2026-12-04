// Load SVG content from a string variable and convert to TIFF using default options and a base URI.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            string baseUri = "about:blank";
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            string outputPath = "output.tiff";

            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, baseUri, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to TIFF at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}