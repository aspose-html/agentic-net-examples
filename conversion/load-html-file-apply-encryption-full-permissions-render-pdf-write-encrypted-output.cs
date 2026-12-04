// Load HTML file, apply PdfRenderingOptions.Encryption with full permissions, render PDF, and write encrypted output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "encrypted_output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Set up PDF rendering options with encryption
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user_pwd",
                "owner_pwd",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyContent |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyTextAnnotations |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.FillForm |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContentWithDisabilities |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.AssembleDocument |
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintingQuality,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            options.Encryption = encryptionInfo;

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render HTML to encrypted PDF
            document.RenderTo(device);

            Console.WriteLine("PDF rendered and encrypted successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}