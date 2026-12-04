// Convert an MHTML stream to PDF with A3 page size using rendering options.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                // Minimal MHTML content with a simple HTML page
                string mhtmlContent = "From: <Saved by WebKit>\r\n" +
                                      "Subject: Sample MHTML\r\n" +
                                      "Date: Thu, 1 Jan 1970 00:00:00 GMT\r\n" +
                                      "MIME-Version: 1.0\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n" +
                                      "Content-Transfer-Encoding: quoted-printable\r\n\r\n" +
                                      "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, MHTML!</h1></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";

                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                PdfSaveOptions options = new PdfSaveOptions();

                // A3 size in points (portrait): 842 x 1191
                options.PageSetup.AnyPage = new Page(new Size(842, 1191));

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML has been successfully converted to PDF at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}