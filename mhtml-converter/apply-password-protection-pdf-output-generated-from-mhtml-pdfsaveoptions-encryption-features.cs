// Apply password protection to PDF output generated from MHTML using PdfSaveOptions encryption features.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mht";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: test@example.com\r\nSubject: Test\r\n\r\n<html><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                pdfOptions.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    ownerPassword: "owner123",
                    userPassword: "user123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                                 Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
            }

            Console.WriteLine("PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}