// Convert EPUB to DOCX with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to change list bullet styles, saving to ListBullets.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "ListBullets.docx";

            if (!System.IO.File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found: {epubPath}");
                return;
            }

            if (!System.IO.File.Exists(cssPath))
            {
                // Create a minimal CSS file to change list bullet styles
                System.IO.File.WriteAllText(cssPath, "ul { list-style-type: square; }");
            }

            string cssContent = System.IO.File.ReadAllText(cssPath);

            using (System.IO.Stream stream = System.IO.File.OpenRead(epubPath))
            {
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}