// Customize page setup in PdfSaveOptions before converting SVG to PDF for specific margin settings.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputSvg";
            string outputFolder = "OutputPdf";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            // Example SVG file creation (if none exist)
            string sampleSvgPath = Path.Combine(inputFolder, "sample.svg");
            if (!File.Exists(sampleSvgPath))
            {
                File.WriteAllText(sampleSvgPath,
                    @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
                        <rect width='200' height='200' fill='lightblue'/>
                        <circle cx='100' cy='100' r='80' fill='orange'/>
                      </svg>");
            }

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg", SearchOption.TopDirectoryOnly);
            foreach (string svgPath in svgFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(svgPath);
                string pdfPath = Path.Combine(outputFolder, fileName + ".pdf");

                PdfSaveOptions options = new PdfSaveOptions();
                // Set custom margins: left=10, top=20, right=10, bottom=20 (points)
                options.PageSetup.AnyPage = new Page(options.PageSetup.AnyPage.Size,
                    new Margin(10, 20, 10, 20));

                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);
                Console.WriteLine($"Converted '{svgPath}' to '{pdfPath}' with custom margins.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}