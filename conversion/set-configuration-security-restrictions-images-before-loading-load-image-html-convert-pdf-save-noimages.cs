// Set Configuration.Security restrictions Images before loading, load image.html, convert to PDF, save noImages.pdf.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "image.html";
            string outputPath = "noImages.pdf";

            // Create a minimal HTML file with an image tag
            string htmlContent = "<html><body><img src='https://example.com/image.png' alt='test'></body></html>";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            // Configure security to restrict images
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Images;

            // Load the HTML document with the security configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration);

            // Prepare PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}