// Load photo.html using HTMLDocument, set resolution to 200 DPI, convert to JPEG, and save photo_200dpi.jpg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "photo.html";
            string outputPath = "photo_200dpi.jpg";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}