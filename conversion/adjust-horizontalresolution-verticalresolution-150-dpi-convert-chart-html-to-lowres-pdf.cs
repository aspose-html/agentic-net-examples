// Adjust HorizontalResolution and VerticalResolution to 150 DPI, then convert chart.html to LowRes.pdf.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "chart.html";
            string savePath = "LowRes.pdf";

            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Chart</title></head><body><h1>Sample Chart</h1><canvas id=\"c\" width=\"400\" height=\"200\"></canvas><script>var canvas=document.getElementById('c');var ctx=canvas.getContext('2d');ctx.fillStyle='lightblue';ctx.fillRect(0,0,400,200);ctx.fillStyle='darkblue';ctx.fillRect(50,150,50,50);ctx.fillRect(150,100,50,100);ctx.fillRect(250,120,50,80);</script></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, savePath);
            Console.WriteLine("Conversion completed: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}