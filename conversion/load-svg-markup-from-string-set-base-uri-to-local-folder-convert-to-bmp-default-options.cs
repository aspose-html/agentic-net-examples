// Load SVG markup from a string, set base URI to local folder, and convert to BMP with default options.

class Program
{
    static void Main()
    {
        try
        {
            string code = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";
            string savePath = "output.bmp";
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            Aspose.Html.Converters.Converter.ConvertSVG(code, ".", options, savePath);
            System.Console.WriteLine("SVG has been successfully converted to BMP.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}