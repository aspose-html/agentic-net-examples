// Load sample.html, set BackgroundColor white, modify PageSetup, and set HorizontalResolution 180 DPI, then save DOCX as doc_bg_white_pagesetup_horiz_180.docx.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Sample</h1></body></html>");
            }

            string outputPath = "doc_bg_white_pagesetup_horiz_180.docx";

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.DocSaveOptions();

            options.BackgroundColor = Color.White;
            options.HorizontalResolution = 180;

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5),
                Aspose.Html.Drawing.Length.FromInches(11));

            var margin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            var page = new Aspose.Html.Drawing.Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}