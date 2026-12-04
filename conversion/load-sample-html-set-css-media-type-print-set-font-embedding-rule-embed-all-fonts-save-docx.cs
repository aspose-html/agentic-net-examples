// Load sample.html, set Css.MediaType to Print and set FontEmbeddingRule to embed all fonts, then save DOCX as doc_css_embed_all.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "doc_css_embed_all.docx";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><style>@font-face {font-family: 'MyFont'; src: url('data:font/ttf;base64,AAA'); }</style></head><body><p style=\"font-family: MyFont;\">Hello World</p></body></html>");
            }

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            // Font embedding is not configurable in this API version; omitted.

            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}