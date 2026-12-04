// Render HTML to TIFF using ImageSaveOptions, saving distinct output as distinct_render.tiff.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, TIFF!</h1></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            string outputPath = "distinct_render.tiff";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}