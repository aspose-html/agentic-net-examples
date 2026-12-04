// Load sample.html, set BackgroundColor to gray and VerticalResolution to 150 DPI, then save DOCX as doc_bg_gray_vert_150.docx.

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
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            string savePath = "doc_bg_gray_vert_150.docx";

            var document = new Aspose.Html.HTMLDocument(documentPath);
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            options.BackgroundColor = System.Drawing.Color.Gray;
            options.VerticalResolution = 150;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}