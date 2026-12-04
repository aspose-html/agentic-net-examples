// Load HTML, set PdfRenderingOptions.Encryption with user password only, render PDF, and store file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user123",
                "",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            options.Encryption = encryptionInfo;

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            document.RenderTo(device);

            Console.WriteLine("PDF generated successfully at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}