// Render HTML to JPEG with FitToWidestContentWidth flag and VerticalResolution set to 150, then save as fitwidest_vres.jpg.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "fitwidest_vres.jpg";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToWidestContentWidth;
            options.VerticalResolution = 150;
            options.HorizontalResolution = 150;

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            var document = new Aspose.Html.HTMLDocument(htmlPath);
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}