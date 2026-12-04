// Convert MHTML to PDF and set PdfSaveOptions.PageSetup margins to one inch on all sides.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path (adjust as needed)
            string mhtmlPath = "sample.mhtml";
            // Output PDF file path
            string pdfPath = "output.pdf";

            // Create a minimal sample MHTML file if it does not exist
            if (!System.IO.File.Exists(mhtmlPath))
            {
                System.IO.File.WriteAllText(mhtmlPath, @"MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello, MHTML!</h1></body></html>
------=_NextPart_000_0000--");
            }

            // Open the MHTML file as a stream
            using (System.IO.FileStream stream = System.IO.File.OpenRead(mhtmlPath))
            {
                // Configure PDF save options with 1-inch margins on all sides
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1));

                // Define a page size (A4) and apply the margin
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.27),
                    Aspose.Html.Drawing.Length.FromInches(11.69));

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);
                pdfOptions.PageSetup.AnyPage = page;

                // Convert MHTML to PDF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, pdfPath);
            }

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}