// Load page.html using HTMLDocument, set BackgroundColor to Beige and Enable UseAntialiasing, convert to BMP, and save beige_antialias.bmp.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "page.html";
            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath, "<html><body><h1>Sample Page</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.Beige;

            string savePath = "beige_antialias.bmp";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}