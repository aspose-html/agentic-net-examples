// Set custom margins and page size in PdfSaveOptions while converting MHTML to PDF for printing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath = "sample.mhtml";
            string pdfPath = "output.pdf";

            if (!File.Exists(mhtmlPath))
            {
                string simpleHtml = "<html><body><h1>Hello MHTML</h1></body></html>";
                File.WriteAllText(mhtmlPath, simpleHtml);
            }

            using (Stream stream = File.OpenRead(mhtmlPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                // Page size: 8.5 x 11 inches
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(11));

                // Margins: 1 inch on each side
                Aspose.Html.Drawing.Margin margins = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1));

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margins);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
            }

            Console.WriteLine("Conversion completed. PDF saved to " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}