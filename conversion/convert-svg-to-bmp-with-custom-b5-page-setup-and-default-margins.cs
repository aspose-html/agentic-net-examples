// Convert SVG to BMP while setting ImageSaveOptions.PageSetup to custom size B5 and default margins.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.svg";
            string outputPath = "output.bmp";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(498, 708),
                new Aspose.Html.Drawing.Margin());

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            System.Console.WriteLine("SVG successfully converted to BMP.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}