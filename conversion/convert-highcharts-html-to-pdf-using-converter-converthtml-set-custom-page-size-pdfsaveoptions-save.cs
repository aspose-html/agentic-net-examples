// Convert Highcharts HTML to PDF using Converter.ConvertHTML, set a custom page size in PdfSaveOptions, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "highcharts.html";
            string savePath = "highcharts.pdf";

            // Create a minimal HTML file with a placeholder for Highcharts
            if (!File.Exists(sourcePath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Highcharts Sample</title>
    <script src='https://code.highcharts.com/highcharts.js'></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            Highcharts.chart('container', {
                chart: { type: 'column' },
                title: { text: 'Sample Highcharts' },
                xAxis: { categories: ['A', 'B', 'C'] },
                series: [{ name: 'Series 1', data: [1, 3, 2] }]
            });
        });
    </script>
</head>
<body>
    <div id='container' style='width:600px; height:400px;'></div>
</body>
</html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(sourcePath);

            // Configure PDF save options with a custom page size
            PdfSaveOptions options = new PdfSaveOptions();

            // Define page size (e.g., A4: 595x842 points) and margins
            Size pageSize = new Size(595, 842);
            Margin pageMargin = new Margin(20, 20, 20, 20);
            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}