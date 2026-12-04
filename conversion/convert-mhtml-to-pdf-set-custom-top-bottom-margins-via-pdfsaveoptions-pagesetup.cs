// Convert MHTML to PDF and set custom top and bottom margins via PdfSaveOptions.PageSetup.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.pdf";

            using (System.IO.FileStream stream = System.IO.File.OpenRead(sourcePath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842);

                Aspose.Html.Drawing.Margin margins = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Unit.FromInches(0.5f), // left
                    Aspose.Html.Drawing.Unit.FromInches(1.0f), // top
                    Aspose.Html.Drawing.Unit.FromInches(0.5f), // right
                    Aspose.Html.Drawing.Unit.FromInches(1.0f)  // bottom
                );

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margins);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}