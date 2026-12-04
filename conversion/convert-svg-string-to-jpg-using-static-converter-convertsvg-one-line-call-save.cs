// Convert an SVG string to JPG using static Converter.ConvertSVG one-line call and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svg = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            string outputPath = "output.jpg";
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertSVG(svg, options, outputPath);
            Console.WriteLine("SVG converted to JPG successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}