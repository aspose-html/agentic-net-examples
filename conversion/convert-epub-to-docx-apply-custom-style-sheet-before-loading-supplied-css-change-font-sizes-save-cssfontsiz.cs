// Convert EPUB to DOCX and apply custom IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to change font sizes, saving to CssFontSize.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "CssFontSize.docx";

            // Create placeholder files if they do not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllBytes(sourcePath, new byte[0]);
            }
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-size: 18px; }");
            }

            using (Stream stream = File.OpenRead(sourcePath))
            {
                string cssContent = File.ReadAllText(cssPath);

                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}