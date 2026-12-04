// Load illustration.html using HTMLDocument, set format to JPEG, set BackgroundColor to Plum, disable UseAntialiasing, convert and write plum_noaa.jpg.

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "illustration.html";
            string outputPath = "plum_noaa.jpg";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.Plum;
            options.UseAntialiasing = false;

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}