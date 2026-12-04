// Load sample.html, modify PageSetup and set VerticalResolution 250 DPI, then save DOCX as doc_pagesetup_vert_250.docx.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose!</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.VerticalResolution = 250;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            string outputPath = "doc_pagesetup_vert_250.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}