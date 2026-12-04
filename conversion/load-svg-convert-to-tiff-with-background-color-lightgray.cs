// Load an SVG file and convert to TIFF with ImageSaveOptions.BackgroundColor set to System.Drawing.Color.LightGray.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String inputPath = "sample.svg";
            System.String outputPath = "output.tiff";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.BackgroundColor = System.Drawing.Color.LightGray;
                options.UseAntialiasing = true;
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine("SVG converted to TIFF successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}