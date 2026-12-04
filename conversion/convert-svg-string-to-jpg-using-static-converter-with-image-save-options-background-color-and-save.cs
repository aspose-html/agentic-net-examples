// Convert an SVG string to JPG using static Converter.ConvertSVG with ImageSaveOptions specifying BackgroundColor and save.

class Program
{
    static void Main()
    {
        try
        {
            string svg = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            string outputPath = "output.jpg";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.White;

            Aspose.Html.Converters.Converter.ConvertSVG(svg, options, outputPath);

            System.Console.WriteLine("SVG converted to JPG successfully: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}