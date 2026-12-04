// Load flyer.html using HTMLDocument, set XpsSaveOptions PageSetup.AnyPage to custom size, set BackgroundColor to LightCyan, set VerticalResolution to 190 DPI, convert and write cyan_190.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "flyer.html";
            string savePath = "cyan_190.xps";

            var document = new Aspose.Html.HTMLDocument(documentPath);
            var options = new Aspose.Html.Saving.XpsSaveOptions();

            options.BackgroundColor = System.Drawing.Color.LightCyan;
            options.VerticalResolution = 190;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(5)),
                new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}