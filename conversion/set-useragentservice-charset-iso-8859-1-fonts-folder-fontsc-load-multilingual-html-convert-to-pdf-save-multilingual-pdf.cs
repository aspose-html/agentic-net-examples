// Set IUserAgentService.CharSet ISO-8859-1 and FontsSettings folder fontsC, load multilingual.html, convert to PDF, save multilingual.pdf.

using System;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "multilingual.html";
            string outputPath = "multilingual.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"ISO-8859-1\"><title>Multilingual</title></head><body><p>English</p><p>中文</p><p>العربية</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.CharSet = "ISO-8859-1";
            userAgentService.FontsSettings.SetFontsLookupFolder("fontsC");

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}