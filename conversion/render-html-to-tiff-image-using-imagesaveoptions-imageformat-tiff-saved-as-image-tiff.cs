// Render HTML to TIFF image using ImageSaveOptions with ImageFormat.Tiff, saving as image.tiff.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<html><body><h1>Hello, TIFF!</h1></body></html>";
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                string outputPath = "image.tiff";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}