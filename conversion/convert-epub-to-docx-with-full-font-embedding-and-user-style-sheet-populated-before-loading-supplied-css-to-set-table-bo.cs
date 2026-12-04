// Convert EPUB to DOCX with FontEmbeddingRule.Full and IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to set table borders, saving to TableBorders.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "TableBorders.docx";
            string cssPath = "style.css";

            // Read CSS content that sets table borders
            string cssContent = File.ReadAllText(cssPath);

            // Create configuration and set the user style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Open the EPUB file as a stream
            using (Stream stream = File.OpenRead(sourcePath))
            {
                // Prepare DOCX save options with full font embedding
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                // Convert EPUB to DOCX
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}