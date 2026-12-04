// Render an HTMLDocument to a JPG image with default quality settings.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, Aspose!</h1></body></html>";
            string baseUri = "about:blank";

            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            string outputPath = "output.jpg";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}