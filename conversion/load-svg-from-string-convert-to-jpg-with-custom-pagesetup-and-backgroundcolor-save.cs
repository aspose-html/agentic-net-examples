// Load SVG from a string, convert to JPG with custom PageSetup and BackgroundColor, then save.

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            string baseUri = "about:blank";
            string outputPath = "output.jpg";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.White;
            options.UseAntialiasing = true;
            options.PageSetup.AnyPage.Size = new Aspose.Html.Drawing.Size(800, 600);
            options.PageSetup.AnyPage.Margin = new Aspose.Html.Drawing.Margin(0);

            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, baseUri, options, outputPath);
            System.Console.WriteLine("SVG converted to JPG successfully: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}