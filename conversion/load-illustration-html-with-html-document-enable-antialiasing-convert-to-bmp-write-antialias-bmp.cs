// Load illustration.html using HTMLDocument, enable UseAntialiasing, convert to BMP, and write antialias.bmp.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string documentPath = "illustration.html";
            string outputPath = "antialias.bmp";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}