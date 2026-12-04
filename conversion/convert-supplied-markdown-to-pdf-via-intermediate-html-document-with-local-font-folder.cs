// Convert supplied Markdown to PDF through an intermediate HTMLDocument configured with a supplied local font folder.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string outputPath = "output.pdf";
            string fontsFolder = "fonts";

            // Create a sample markdown file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
            }

            // Ensure the fonts folder exists (can be populated with custom fonts)
            if (!System.IO.Directory.Exists(fontsFolder))
            {
                System.IO.Directory.CreateDirectory(fontsFolder);
            }

            // Configure Aspose.HTML to use the local fonts folder
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Convert Markdown to an HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Convert the HTMLDocument to PDF
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, pdfOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}