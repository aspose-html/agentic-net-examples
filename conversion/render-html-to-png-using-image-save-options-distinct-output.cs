// Render HTML to PNG using ImageSaveOptions, saving distinct output as distinct_render.png.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, Aspose!</h1></body></html>";
            string outputPath = "distinct_render.png";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("Rendered PNG saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}