// Render an HTML page containing a supplied local Highcharts chart to PDF using HtmlRenderer with default settings and save output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "chart.html";
            string outputPath = "chart.pdf";

            if (!File.Exists(sourcePath))
            {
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
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            renderer.Render(pdfDevice, document);

            pdfDevice.Dispose();
            document.Dispose();

            Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}