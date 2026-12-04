// Render HTML to PNG with AnyPage Size(20,20) and FitToContentWidth flag, then save as anyfitwidth.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div style='width:200px;height:100px;background:lightblue;'>Sample</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20));
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth;

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "anyfitwidth.png");
            document.RenderTo(device);

            Console.WriteLine("Rendered to anyfitwidth.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}