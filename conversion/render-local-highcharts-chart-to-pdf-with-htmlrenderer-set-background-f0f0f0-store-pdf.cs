// Using supplied local HTML, render a supplied local Highcharts chart to PDF using HtmlRenderer, set background color to #F0F0F0, and store the PDF.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "chart.html";
            string outputPath = "chart.pdf";

            // Create a minimal HTML file with a Highcharts chart if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = @"
<!DOCTYPE html>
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
                chart: { type: 'column' },
                title: { text: 'Sample Chart' },
                xAxis: { categories: ['A', 'B', 'C', 'D'] },
                yAxis: { title: { text: 'Values' } },
                series: [{ name: 'Series 1', data: [1, 3, 2, 4] }]
            });
        });
    </script>
</body>
</html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = Color.FromArgb(0xF0, 0xF0, 0xF0);
            // Optional: set page size (A4 in points)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));

            // Create PDF device with the specified options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render the HTML document to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}