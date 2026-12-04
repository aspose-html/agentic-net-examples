// Convert SVG to BMP while setting ImageSaveOptions.UseAntialiasing to false and background color to DarkGray.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string documentPath = "input.svg";
            string savePath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                System.IO.File.WriteAllText(documentPath, svgContent);
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = false;
            options.BackgroundColor = System.Drawing.Color.DarkGray;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine("SVG has been successfully converted to BMP.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}