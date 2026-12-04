// Create PdfSaveOptions with BackgroundColor Transparent, convert transparent.html to TransparentBackground.pdf preserving original appearance.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "transparent.html";
            string savePath = "TransparentBackground.pdf";

            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><style>body{background:transparent;}</style></head><body><div style='width:200px;height:200px;background:rgba(255,0,0,0.5);'></div></body></html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.Transparent;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}