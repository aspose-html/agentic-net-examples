// Convert EPUB to DOCX with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to enforce right-to-left text direction, saving to RTL.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string cssPath = "rtl.css";
            string outputPath = "RTL.docx";

            // Create placeholder files if they do not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllBytes(sourcePath, new byte[0]);
            }
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { direction: rtl; }");
            }

            System.IO.Stream stream = System.IO.File.OpenRead(sourcePath);
            string cssContent = System.IO.File.ReadAllText(cssPath);

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}