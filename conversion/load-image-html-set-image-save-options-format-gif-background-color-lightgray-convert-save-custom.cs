// Load image.html using HTMLDocument, set ImageSaveOptions format to GIF and BackgroundColor to LightGray, convert and save custom.gif.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "image.html";
            string outputPath = "custom.gif";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.BackgroundColor = System.Drawing.Color.LightGray;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}