// Convert EPUB to DOCX with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to replace default fonts, saving to CssFontReplace.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "CssFontReplace.docx";

            // Create a simple CSS file (replace fonts)
            System.IO.File.WriteAllText(cssPath, "body { font-family: 'Arial', sans-serif; }");

            // Open EPUB file stream
            using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
            {
                // Read CSS content
                string cssContent = System.IO.File.ReadAllText(cssPath);

                // Create configuration and set user style sheet
                using (Aspose.Html.Configuration configuration = new Aspose.Html.Configuration())
                {
                    Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                    userAgent.UserStyleSheet = cssContent;

                    // Set DOCX save options
                    Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                    options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                    // Convert EPUB to DOCX with custom CSS
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}