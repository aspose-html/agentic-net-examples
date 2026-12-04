// Load SVG from a string, set ImageSaveOptions.VerticalResolution to 250 DPI, and convert to BMP.

class Program
{
    static void Main()
    {
        try
        {
            System.String code = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            System.String savePath = "output.bmp";
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.VerticalResolution = 250;
            Aspose.Html.Converters.Converter.ConvertSVG(code, ".", options, savePath);
            System.Console.WriteLine("SVG successfully converted to BMP: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}