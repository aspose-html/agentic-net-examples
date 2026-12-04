// Load picture.html using HTMLDocument, enable UseAntialiasing, convert to PNG, and save smooth.png.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlPath = "picture.html";
            string outputPath = "smooth.png";

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}