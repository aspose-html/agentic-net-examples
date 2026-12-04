// Render an MHTML document to PDF via MhtmlRenderer, define a custom background color, and save the PDF.

using System;
using System.IO;
using System.Drawing;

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
                string mhtmlContent = "From: <test@example.com>\r\nSubject: Test\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            using (Stream stream = File.OpenRead(mhtmlPath))
            {
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
                pdfOptions.BackgroundColor = System.Drawing.Color.AliceBlue;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, pdfPath);
            }

            Console.WriteLine("PDF saved to " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}