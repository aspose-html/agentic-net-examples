// Apply CSS media type “screen” in ImageSaveOptions before converting HTML to BMP for screen rendering.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.html";
            string savePath = "output.bmp";

            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head><style>body {background: lightblue;}</style></head><body><h1>Hello World</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;
            options.UseAntialiasing = false;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.Beige;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("Conversion completed. Output saved to " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}