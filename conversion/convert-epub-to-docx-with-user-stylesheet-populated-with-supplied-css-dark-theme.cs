// Convert EPUB to DOCX with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to enforce a dark theme, saving to DarkTheme.docx.

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "dark-theme.css";
            string outputPath = "DarkTheme.docx";

            // Create minimal placeholder files if they do not exist
            if (!System.IO.File.Exists(epubPath))
            {
                System.IO.File.WriteAllBytes(epubPath, new byte[0]);
            }
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { background-color: #000; color: #fff; }");
            }

            System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath);
            string cssContent = System.IO.File.ReadAllText(cssPath);

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);

            epubStream.Dispose();

            System.Console.WriteLine("EPUB converted to DOCX with dark theme successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}