// Render a supplied local Chart.js chart HTMLDocument to PDF using PdfDevice, specify a custom page size, and write the PDF.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "chart.html";
                string outputPath = "chart.pdf";

                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(sourcePath,
                        "<!DOCTYPE html><html><head><script src=\"https://cdn.jsdelivr.net/npm/chart.js\"></script></head><body><canvas id=\"myChart\" width=\"400\" height=\"400\"></canvas><script>var ctx = document.getElementById('myChart').getContext('2d');var myChart = new Chart(ctx,{type:'bar',data:{labels:['Red','Blue','Yellow','Green','Purple','Orange'],datasets:[{label:'# of Votes',data:[12,19,3,5,2,3],backgroundColor:['rgba(255, 99, 132, 0.2)','rgba(54, 162, 235, 0.2)','rgba(255, 206, 86, 0.2)','rgba(75, 192, 192, 0.2)','rgba(153, 102, 255, 0.2)','rgba(255, 159, 64, 0.2)'],borderColor:['rgba(255,99,132,1)','rgba(54, 162, 235, 1)','rgba(255, 206, 86, 1)','rgba(75, 192, 192, 1)','rgba(153, 102, 255, 1)','rgba(255, 159, 64, 1)'],borderWidth:1}]},options:{scales:{y:{beginAtZero:true}}});</script></body></html>");
                }

                var document = new Aspose.Html.HTMLDocument(sourcePath);

                var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5f),
                        Aspose.Html.Drawing.Length.FromInches(11f)));
                options.PageSetup.AnyPage = page;

                var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
                var renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}