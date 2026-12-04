// Convert EPUB to DOCX with FontEmbeddingRule.Full, Css.MediaType set to Print, and margins of 0.75 inch, saving to FontsCssMargins.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "FontsCssMargins.docx";

            using (FileStream stream = File.OpenRead(sourcePath))
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();

                // Embed all fonts
                options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

                // Set CSS media type to Print
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                // Set page margins to 0.75 inch
                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5),
                        Aspose.Html.Drawing.Length.FromInches(11)),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Length.FromInches(0.75)));

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}