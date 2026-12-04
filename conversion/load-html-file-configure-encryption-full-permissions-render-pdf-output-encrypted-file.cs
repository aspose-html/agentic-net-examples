// Load HTML file, configure PdfRenderingOptions.Encryption with full permissions, render PDF, and output encrypted file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "encrypted.pdf";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure PDF rendering options with full permissions encryption
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions allPermissions =
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyContent |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyTextAnnotations |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.FillForm |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContentWithDisabilities |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.AssembleDocument |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintingQuality;

            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    "user_pwd",
                    "owner_pwd",
                    allPermissions,
                    Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            options.Encryption = encryptionInfo;

            // Create PDF device and render
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
            document.RenderTo(device);

            Console.WriteLine("Encrypted PDF created successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}