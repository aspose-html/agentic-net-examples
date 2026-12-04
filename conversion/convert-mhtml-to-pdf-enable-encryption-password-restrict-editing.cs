// Convert MHTML to PDF and enable Encryption with a password to restrict editing.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                    new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                        "userPassword",
                        "ownerPassword",
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                        Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

                options.Encryption = encryptionInfo;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed. PDF saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}