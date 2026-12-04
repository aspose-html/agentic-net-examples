// Load HTML string, set ImageRenderingOptions.HorizontalResolution 350, VerticalResolution 350, render PNG, and write file.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            string outputPath = "output.png";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 350;
            options.VerticalResolution = 350;

            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}