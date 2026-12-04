// Render a supplied local Highcharts chart HTMLDocument to PDF with HtmlRenderer, set a custom background color, and store the PDF.

using System;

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
                string sampleHtml = "<!DOCTYPE html><html><head><script src=\"https://code.highcharts.com/highcharts.js\"></script></head><body><div id=\"container\" style=\"width:600px;height:400px;\"></div><script>Highcharts.chart('container',{title:{text:'Sample Chart'},series:[{data:[1,3,2,4]}]});</script></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.AliceBlue;

            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}