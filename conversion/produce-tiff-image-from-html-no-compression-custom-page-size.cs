// Produce a TIFF image from HTML with No compression and a custom page size.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromInches(8),
                Aspose.Html.Drawing.Unit.FromInches(10));
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize);

            string outputPath = "output.tiff";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("TIFF image saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}