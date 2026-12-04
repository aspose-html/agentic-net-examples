// Load sample.html, assign DocSaveOptions.BackgroundColor to light gray, then save DOCX as doc_bg_gray.docx.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightGray;
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            string outputPath = "doc_bg_gray.docx";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}