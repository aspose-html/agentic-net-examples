// Set IUserAgentService.CharSet ISO-8859-1 and enable sandbox Scripts, load legacy.html, convert to PDF, save charsetNoScripts.pdf.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "legacy.html";
            string outputPath = "charsetNoScripts.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><meta charset=\"ISO-8859-1\"><title>Legacy</title></head><body><p>Sample content.</p></body></html>");
            }

            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.CharSet = "ISO-8859-1";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}