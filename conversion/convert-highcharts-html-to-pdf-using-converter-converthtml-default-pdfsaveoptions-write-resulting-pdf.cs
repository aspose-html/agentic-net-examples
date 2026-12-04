// Convert Highcharts HTML to PDF using Converter.ConvertHTML with default PdfSaveOptions and write the resulting PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "highcharts.html";
            string outputPath = "highcharts.pdf";

            // Create a minimal Highcharts HTML file
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Highcharts Sample</title>
    <script src='https://code.highcharts.com/highcharts.js'></script>
</head>
<body>
    <div id='container' style='width:600px; height:400px;'></div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            Highcharts.chart('container', {
                chart: { type: 'line' },
                title: { text: 'Sample Chart' },
                series: [{ name: 'Data', data: [1,3,2,4] }]
            });
        });
    </script>
</body>
</html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(sourcePath);

            // Use default PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"PDF successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}