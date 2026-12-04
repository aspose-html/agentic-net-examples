// Convert an HTML string to PNG using the one-line Converter.ConvertHTML method and save to result.png.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, Aspose!</h1></body></html>";
            string baseUri = "about:blank";
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            string outputPath = "result.png";
            Aspose.Html.Converters.Converter.ConvertHTML(html, baseUri, options, outputPath);
            System.Console.WriteLine("Conversion completed. Saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}