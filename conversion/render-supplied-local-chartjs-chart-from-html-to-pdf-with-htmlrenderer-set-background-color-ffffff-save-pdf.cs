// Using supplied local HTML, render a supplied local Chart.js chart to PDF with HtmlRenderer, set background color to #FFFFFF, and save the PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path and output PDF path
            string htmlPath = "input.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file with a Chart.js chart if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Chart</title><script src=\"https://cdn.jsdelivr.net/npm/chart.js\"></script></head><body><canvas id=\"myChart\" width=\"400\" height=\"200\"></canvas><script>var ctx=document.getElementById('myChart').getContext('2d');new Chart(ctx,{type:'bar',data:{labels:['A','B','C'],datasets:[{label:'Demo',data:[10,20,30],backgroundColor:['red','green','blue']}]}});</script></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set PDF rendering options with white background
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions()
            {
                BackgroundColor = System.Drawing.Color.White
            };

            // Create PDF device with the options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            // Render the HTML document to PDF using HtmlRenderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            System.Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}