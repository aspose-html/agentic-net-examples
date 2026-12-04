// Render an HTML page containing a supplied local Chart.js chart to PDF using HtmlRenderer with default configuration and save the PDF.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define HTML content with Chart.js chart
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<script src=""https://cdn.jsdelivr.net/npm/chart.js""></script>
</head>
<body>
<canvas id=""myChart"" width=""400"" height=""200""></canvas>
<script>
var ctx = document.getElementById('myChart').getContext('2d');
var myChart = new Chart(ctx, {
    type: 'bar',
    data: {
        labels: ['Red', 'Blue', 'Yellow', 'Green', 'Purple', 'Orange'],
        datasets: [{
            label: '# of Votes',
            data: [12, 19, 3, 5, 2, 3],
            backgroundColor: [
                'rgba(255, 99, 132, 0.2)',
                'rgba(54, 162, 235, 0.2)',
                'rgba(255, 206, 86, 0.2)',
                'rgba(75, 192, 192, 0.2)',
                'rgba(153, 102, 255, 0.2)',
                'rgba(255, 159, 64, 0.2)'
            ],
            borderColor: [
                'rgba(255,99,132,1)',
                'rgba(54, 162, 235, 1)',
                'rgba(255, 206, 86, 1)',
                'rgba(75, 192, 192, 1)',
                'rgba(153, 102, 255, 1)',
                'rgba(255, 159, 64, 1)'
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

            // Load HTML into document (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Define output PDF path
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "chart.pdf");

            // Create PDF device
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdfPath);

            // Render HTML to PDF using default configuration
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);

            Console.WriteLine("PDF successfully saved to: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}