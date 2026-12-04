// Using supplied local HTML, configure UserAgentService.UserStyleSheet with CSS defining @page margin-top 2cm, then render PDF.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            string css = "@page { margin-top: 2cm; }";
            userAgentService.UserStyleSheet = css;

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("PDF generated successfully at: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}