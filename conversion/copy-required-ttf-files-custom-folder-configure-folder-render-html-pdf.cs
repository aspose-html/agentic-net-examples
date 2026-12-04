// Copy required .ttf files into a custom folder, configure the folder, and render HTML to PDF.

using System;
using System.IO;
using System.Reflection;

class Program
{
    static void Main()
    {
        try
        {
            // Determine base directory of the executable
            string baseDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            // Define source folder for .ttf files (could be empty) and custom lookup folder
            string fontsSourceDir = Path.Combine(baseDir, "FontsSource");
            string fontsLookupDir = Path.Combine(baseDir, "CustomFonts");

            // Ensure the custom fonts folder exists
            if (!Directory.Exists(fontsLookupDir))
                Directory.CreateDirectory(fontsLookupDir);

            // Copy .ttf files from source to lookup folder if source exists
            if (Directory.Exists(fontsSourceDir))
            {
                foreach (string ttfPath in Directory.GetFiles(fontsSourceDir, "*.ttf"))
                {
                    string destPath = Path.Combine(fontsLookupDir, Path.GetFileName(ttfPath));
                    File.Copy(ttfPath, destPath, true);
                }
            }
            else
            {
                // Create a dummy .ttf file for demonstration purposes
                string dummyTtf = Path.Combine(fontsLookupDir, "DummyFont.ttf");
                if (!File.Exists(dummyTtf))
                    File.WriteAllBytes(dummyTtf, new byte[0]);
            }

            // Define input HTML and output PDF paths
            string inputHtmlPath = Path.Combine(baseDir, "sample.html");
            string outputPdfPath = Path.Combine(baseDir, "output.pdf");

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Sample</title></head><body><p style='font-family:\"DummyFont\";'>Hello, Aspose HTML with custom font!</p></body></html>";
                File.WriteAllText(inputHtmlPath, htmlContent);
            }

            // Configure Aspose.HTML to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsLookupDir);

            // Load the HTML document with the custom configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath, configuration);

            // Convert the HTML document to PDF
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine("PDF successfully generated at: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}