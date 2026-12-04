// Render an HTML document to a multi‑page TIFF image with custom DPI settings via ImageDevice.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "output.tiff";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<html><body>" +
                    "<h1>Page 1</h1>" +
                    "<div style='page-break-after:always;'></div>" +
                    "<h1>Page 2</h1>" +
                    "</body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Rendering.Image.ImageRenderingOptions options =
                new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;

            Aspose.Html.Rendering.Image.ImageDevice device =
                new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}