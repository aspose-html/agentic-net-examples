// Load sample.html, set Css.MediaType to Print, modify PageSetup, and set VerticalResolution 180 DPI, then save DOCX as doc_css_pagesetup_vert_180.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "doc_css_pagesetup_vert_180.docx";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            var options = new Aspose.Html.Saving.DocSaveOptions();

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Modify PageSetup
            var size = new Aspose.Html.Drawing.Size(595, 842); // A4 size in points
            var page = new Aspose.Html.Drawing.Page(size);
            options.PageSetup.AnyPage = page;

            // Set vertical resolution to 180 DPI
            options.VerticalResolution = 180;

            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}