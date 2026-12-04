// Load layout.html using HTMLDocument, set ImageSaveOptions resolution 150 DPI, convert to PNG, and save medium.png.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "layout.html";
            string outputPath = "medium.png";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}