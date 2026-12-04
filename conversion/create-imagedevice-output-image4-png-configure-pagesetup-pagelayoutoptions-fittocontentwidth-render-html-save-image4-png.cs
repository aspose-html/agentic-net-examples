// Create ImageDevice with output path "image4.png", configure PageSetup.PageLayoutOptions with FitToContentWidth, render HTML, then save as image4.png.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth;
                var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "image4.png");
                document.RenderTo(device);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}