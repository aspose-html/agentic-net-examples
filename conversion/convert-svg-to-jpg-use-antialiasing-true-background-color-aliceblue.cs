// Convert an SVG file to JPG with UseAntialiasing true and BackgroundColor set to AliceBlue, then save.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String documentPath = "sample.svg";
                System.String savePath = "output.jpg";

                if (!System.IO.File.Exists(documentPath))
                {
                    System.String svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                    System.IO.File.WriteAllText(documentPath, svgContent);
                }

                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

                System.Console.WriteLine("SVG converted to JPG successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}