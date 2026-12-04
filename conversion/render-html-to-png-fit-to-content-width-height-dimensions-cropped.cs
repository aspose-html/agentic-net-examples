// Render HTML to PNG with FitToContentWidth and FitToContentHeight flags to fit output dimensions and save as cropped.png.

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello World</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth | Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "cropped.png");
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}