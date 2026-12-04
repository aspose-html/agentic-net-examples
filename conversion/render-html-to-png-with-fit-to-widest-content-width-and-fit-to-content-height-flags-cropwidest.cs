// Render HTML to PNG with FitToWidestContentWidth and FitToContentHeight flags and save as cropwidest.png.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div style='width:2000px;height:100px;background:lightblue;'>Wide content</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToWidestContentWidth | Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            string outputPath = "cropwidest.png";
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}