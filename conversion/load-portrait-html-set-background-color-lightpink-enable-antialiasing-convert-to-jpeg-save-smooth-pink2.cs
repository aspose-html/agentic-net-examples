// Load portrait.html using HTMLDocument, set BackgroundColor to LightPink, enable UseAntialiasing, convert to JPEG, and save smooth_pink2.jpg.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlPath = "portrait.html";
            string outputPath = "smooth_pink2.jpg";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.LightPink;

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}