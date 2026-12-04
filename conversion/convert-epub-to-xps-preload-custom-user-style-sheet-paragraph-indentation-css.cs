// Convert EPUB to XPS with custom IUserAgentService.UserStyleSheet populated before loading with supplied CSS text that changes paragraph indentation, saving to ParagraphIndent.xps.

public class Program
{
    public static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "ParagraphIndent.xps";

            System.IO.Stream stream = System.IO.File.OpenRead(epubPath);
            string cssContent = System.IO.File.ReadAllText(cssPath);

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);

            stream.Dispose();

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}