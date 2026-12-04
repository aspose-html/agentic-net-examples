// Render HTML to JPEG after setting AnyPage to Size(20,20) and ImageFormat to Jpeg, then save.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg)
            {
                PageSetup = { AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20)) }
            };

            string outputPath = "output.jpg";
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}