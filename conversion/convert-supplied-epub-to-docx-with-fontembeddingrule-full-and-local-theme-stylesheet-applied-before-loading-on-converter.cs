// Convert supplied EPUB to DOCX with FontEmbeddingRule.Full and a supplied local theme stylesheet applied before loading through IUserAgentService.UserStyleSheet on the converter Configuration.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string outputPath = "output.docx";
            string cssPath = "theme.css";

            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial; }");
            }

            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found: {epubPath}");
                return;
            }

            using (Stream epubStream = File.OpenRead(epubPath))
            {
                string cssContent = File.ReadAllText(cssPath);

                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}