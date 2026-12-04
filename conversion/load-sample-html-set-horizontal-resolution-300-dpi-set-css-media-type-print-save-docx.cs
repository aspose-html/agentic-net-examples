// Load sample.html, set HorizontalResolution to 300 DPI and set Css.MediaType to Print, then save DOCX as doc_horiz_300_css.docx.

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

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.HorizontalResolution = 300;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            string outputPath = "doc_horiz_300_css.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}