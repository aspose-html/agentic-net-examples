// Batch process MHTML newsletters, converting each to PDF with embedded fonts for consistent appearance.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define folders
            string inputFolder = "InputMhtml";
            string outputFolder = "OutputPdf";
            string fontsFolder = "Fonts";

            // Ensure folders exist
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);
            Directory.CreateDirectory(fontsFolder);

            // Configure font lookup
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Process each MHTML file
            string[] mhtmlFiles = Directory.GetFiles(inputFolder, "*.mhtml");
            foreach (string mhtmlPath in mhtmlFiles)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(mhtmlPath);
                string pdfPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                    // Note: PDF font embedding is handled automatically; explicit control is not available.
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, pdfPath);
                }

                Console.WriteLine($"Converted '{mhtmlPath}' to '{pdfPath}'.");
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}