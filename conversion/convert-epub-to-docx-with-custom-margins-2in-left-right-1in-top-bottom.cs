// Convert EPUB to DOCX with custom margins of 2 inches left/right and 1 inch top/bottom, saving to WideMargins.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "WideMargins.docx";

            var options = new Aspose.Html.Saving.DocSaveOptions();

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5),
                Aspose.Html.Drawing.Length.FromInches(11));

            var margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(2), // left
                Aspose.Html.Drawing.Length.FromInches(1), // top
                Aspose.Html.Drawing.Length.FromInches(2), // right
                Aspose.Html.Drawing.Length.FromInches(1)  // bottom
            );

            var page = new Aspose.Html.Drawing.Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}