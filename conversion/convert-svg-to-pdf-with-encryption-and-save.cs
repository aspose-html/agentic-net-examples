// Convert an SVG file to PDF using static Converter.ConvertSVG with PdfSaveOptions specifying Encryption and save.

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "result.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "userPassword",
                "ownerPassword",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            System.Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}