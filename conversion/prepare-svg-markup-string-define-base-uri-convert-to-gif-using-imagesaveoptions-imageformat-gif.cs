// Prepare SVG markup as a string, define a base URI, and convert it to GIF using ImageSaveOptions with ImageFormat.Gif.

public class Program
{
    public static void Main()
    {
        try
        {
            string svg = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            string baseUri = "about:blank";
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            string outputPath = "output.gif";
            Aspose.Html.Converters.Converter.ConvertSVG(svg, baseUri, options, outputPath);
            System.Console.WriteLine("SVG converted to GIF successfully: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}