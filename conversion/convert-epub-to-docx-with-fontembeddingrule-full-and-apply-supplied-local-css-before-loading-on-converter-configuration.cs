// Convert supplied EPUB to DOCX with FontEmbeddingRule.Full and supplied local CSS applied before loading through IUserAgentService.UserStyleSheet on the converter Configuration.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "output.docx";

            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial; }");
            }

            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found: {epubPath}");
                return;
            }

            System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath);
            string cssContent = System.IO.File.ReadAllText(cssPath);

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}