// Load document.html using HTMLDocument, convert to JPEG with default ImageSaveOptions, and save image.jpg.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlPath = "document.html";
                string outputPath = "image.jpg";

                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                var document = new Aspose.Html.HTMLDocument(htmlPath);
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}