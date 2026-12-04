// Render HTML to PNG with AnyPage Size(20,20) and FitToContentHeight flag, then save as anyfitheight.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello World</h1></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Rendering.Image.ImageRenderingOptions options =
                new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20));
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            Aspose.Html.Rendering.Image.ImageDevice device =
                new Aspose.Html.Rendering.Image.ImageDevice(options, "anyfitheight.png");

            document.RenderTo(device);

            Console.WriteLine("HTML rendered to anyfitheight.png successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}