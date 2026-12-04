// Load sample.html, set BackgroundColor white, set Css.MediaType to Print, set HorizontalResolution 210 DPI, then save DOCX as doc_bg_white_css_horiz_210.docx.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.BackgroundColor = System.Drawing.Color.White;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            options.HorizontalResolution = 210;

            string outputPath = "doc_bg_white_css_horiz_210.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}