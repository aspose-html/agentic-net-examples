// Set JpegQuality to 70, convert gallery.html to CompressedImages.pdf using PdfSaveOptions.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "gallery.html";
            string pdfPath = "CompressedImages.pdf";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 70;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}