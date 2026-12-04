// Render a supplied local Highcharts chart HTMLDocument to PDF via HtmlRenderer, apply an eight-second timeout, and save the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "chart.html";
            string savePath = "chart.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <script src=""https://code.highcharts.com/highcharts.js""></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            Highcharts.chart('container', {
                chart: { type: 'column' },
                title: { text: 'Sample Chart' },
                series: [{ name: 'Data', data: [1,3,2,4] }]
            });
        });
    </script>
</head>
<body>
    <div id=""container"" style=""width:600px; height:400px;""></div>
</body>
</html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(savePath);
            renderer.Render(device, System.TimeSpan.FromSeconds(8), document);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}