// Enable IsTaggedPdf, convert article.html to TaggedDocument.pdf using PdfSaveOptions.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "article.html";
            string savePath = "TaggedDocument.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.IsTaggedPdf = true;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}