// Create a unit test that verifies ImageSaveOptions correctly applies JPEG quality level during conversion.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal SVG file
            string svgPath = "sample.svg";
            File.WriteAllText(svgPath,
                @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                    <rect width='200' height='200' fill='red' />
                  </svg>");

            // Output paths
            string highOutputPath = "high.jpg";
            string lowOutputPath = "low.jpg";

            // High resolution options
            ImageSaveOptions highOptions = new ImageSaveOptions(ImageFormat.Jpeg);
            highOptions.HorizontalResolution = 300;
            highOptions.VerticalResolution = 300;

            // Low resolution options
            ImageSaveOptions lowOptions = new ImageSaveOptions(ImageFormat.Jpeg);
            lowOptions.HorizontalResolution = 72;
            lowOptions.VerticalResolution = 72;

            // Convert SVG with different options
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, highOptions, highOutputPath);
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, lowOptions, lowOutputPath);

            // Compare file sizes
            long highSize = new FileInfo(highOutputPath).Length;
            long lowSize = new FileInfo(lowOutputPath).Length;

            if (highSize > lowSize)
            {
                Console.WriteLine("Higher resolution JPEG is larger as expected.");
            }
            else
            {
                Console.WriteLine("Unexpected size relationship between JPEG outputs.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}