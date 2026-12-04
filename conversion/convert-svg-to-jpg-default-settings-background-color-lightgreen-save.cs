// Convert an SVG file to JPG with default settings except BackgroundColor set to LightGreen, then save.

class Program
{
    static void Main()
    {
        try
        {
            System.String inputPath = "sample.svg";
            System.String outputPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.LightGreen;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            System.Console.WriteLine("SVG has been successfully converted to JPG.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}