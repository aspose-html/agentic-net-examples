// Convert MHTML to PDF and enable Encryption with a password using PdfSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.mhtml");
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.pdf");

            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\r\nSubject: \r\nDate: \r\nMIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D6C0E0.12345678\"\r\n\r\n------=_NextPart_000_0000_01D6C0E0.12345678\r\nContent-Type: text/html; charset=\"utf-8\"\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n\r\n------=_NextPart_000_0000_01D6C0E0.12345678--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions
            {
                Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    ownerPassword: "owner123",
                    userPassword: "user123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument | Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128)
            };

            Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);

            Console.WriteLine("MHTML converted to encrypted PDF successfully.");
            stream.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}