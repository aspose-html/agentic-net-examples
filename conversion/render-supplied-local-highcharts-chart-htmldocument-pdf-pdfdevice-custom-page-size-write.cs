// Render a supplied local Highcharts chart HTMLDocument to PDF using PdfDevice, define a custom page size, and write the PDF.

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
                string sampleHtml = "<!DOCTYPE html><html><head><script src=\"https://code.highcharts.com/highcharts.js\"></script></head><body><div id=\"container\" style=\"width:600px;height:400px;\"></div><script>Highcharts.chart('container',{title:{text:'Sample Chart'}, series:[{data:[1,3,2,4]}]});</script></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points

            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);
            document.RenderTo(device);

            Console.WriteLine("PDF saved to " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}