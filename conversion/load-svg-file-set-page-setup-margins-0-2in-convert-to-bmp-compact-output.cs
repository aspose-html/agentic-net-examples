// Load SVG from file, set PageSetup margins to 0.2 in, and convert to BMP for compact output.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "sample.bmp";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>");
            }

            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            Length marginLength = Unit.FromInches(0.2);
            Margin margin = new Margin(marginLength);
            Size size = new Size(800, 600);
            Page page = new Page(size, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);
            Console.WriteLine("SVG converted to BMP successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}