// Set Configuration.Security restrictions Scripts before loading, load script.html, convert to PDF, save noScripts.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "script.html");
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "noScripts.pdf");

            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><script>console.log('Hello');</script><p>Sample content.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}