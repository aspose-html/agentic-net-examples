// Set Configuration.Security restrictions Scripts and Images before loading, load mixed.html, convert to PDF, save restricted.pdf.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "mixed.html";
            string outputPath = "restricted.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title><script>console.log('test');</script></head><body><h1>Hello</h1><img src='https://example.com/image.png' /></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                config.Security |= Aspose.Html.Sandbox.Scripts;
                config.Security |= Aspose.Html.Sandbox.Images;

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config))
                {
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}