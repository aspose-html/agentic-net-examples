// Render a supplied local Chart.js chart HTMLDocument to PDF via HtmlRenderer, apply a six-second timeout, and save the PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "chart.html";
            string outputPath = "chart.pdf";

            // Create a minimal Chart.js HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <script src=""https://cdn.jsdelivr.net/npm/chart.js""></script>
</head>
<body>
    <canvas id=""myChart"" width=""400"" height=""400""></canvas>
    <script>
        var ctx = document.getElementById('myChart').getContext('2d');
        new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Red','Blue','Yellow','Green','Purple','Orange'],
                datasets: [{
                    label: '# of Votes',
                    data: [12,19,3,5,2,3],
                    backgroundColor: [
                        'rgba(255,99,132,0.2)','rgba(54,162,235,0.2)','rgba(255,206,86,0.2)',
                        'rgba(75,192,192,0.2)','rgba(153,102,255,0.2)','rgba(255,159,64,0.2)'
                    ],
                    borderColor: [
                        'rgba(255,99,132,1)','rgba(54,162,235,1)','rgba(255,206,86,1)',
                        'rgba(75,192,192,1)','rgba(153,102,255,1)','rgba(255,159,64,1)'
                    ],
                    borderWidth: 1
                }]
            },
            options: {
                scales: {
                    y: { beginAtZero: true }
                }
            }
        });
    </script>
</body>
</html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Configure JavaScript timeout (6 seconds)
            var config = new Aspose.Html.Configuration();
            var runtimeService = config.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(6);

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Prepare PDF device
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);

            // Render HTML to PDF with a six‑second timeout
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, TimeSpan.FromSeconds(6), document);

            Console.WriteLine("PDF successfully saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}