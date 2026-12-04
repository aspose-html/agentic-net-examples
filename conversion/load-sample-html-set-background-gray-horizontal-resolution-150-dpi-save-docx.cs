// Load sample.html, set BackgroundColor to gray and HorizontalResolution to 150 DPI, then save DOCX as doc_bg_gray_horiz_150.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.html";
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(documentPath);
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Gray;
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            string savePath = "doc_bg_gray_horiz_150.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("Conversion completed: " + savePath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}