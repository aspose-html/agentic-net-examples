// Load page.html using HTMLDocument, convert to PNG with default ImageSaveOptions, and save output.png.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "page.html";
            string outputPath = "output.png";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            var document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}