// Convert EPUB to DOCX with custom margins of 1 inch on all sides, saving to OneInchMargins.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "OneInchMargins.docx";

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(11)),
                new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1)));

            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}