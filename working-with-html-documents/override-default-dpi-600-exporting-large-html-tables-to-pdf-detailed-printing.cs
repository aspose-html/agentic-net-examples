// Override default DPI to 600 when exporting large HTML tables to PDF for detailed printing.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal sample HTML file with a large table if it doesn't exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Large Table</title></head><body><table border=\"1\">";
                for (int i = 1; i <= 200; i++)
                {
                    sampleHtml += "<tr>";
                    for (int j = 1; j <= 10; j++)
                    {
                        sampleHtml += $"<td>Row {i} Col {j}</td>";
                    }
                    sampleHtml += "</tr>";
                }
                sampleHtml += "</table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Read HTML content and determine base URI
            string htmlContent = File.ReadAllText(inputPath);
            string baseUri = new Uri(Path.GetFullPath(inputPath)).AbsoluteUri;

            // Configure PDF save options with high DPI
            var options = new PdfSaveOptions();
            options.HorizontalResolution = 600;
            options.VerticalResolution = 600;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}