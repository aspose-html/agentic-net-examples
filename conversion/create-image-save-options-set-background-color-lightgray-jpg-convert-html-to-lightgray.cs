// Create ImageSaveOptions, set BackgroundColor to lightgray for JPG, and convert HTML to lightGray.jpg.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            string baseUri = "about:blank";
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.LightGray;
            string outputPath = "lightGray.jpg";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}