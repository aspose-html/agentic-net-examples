// Configure ImageSaveOptions to set JPEG DPI to 300, then render a high‑resolution canvas and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content with a high‑resolution canvas
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<canvas id='c' width='2000' height='2000'></canvas>" +
                                 "<script>" +
                                 "var canvas=document.getElementById('c');" +
                                 "var ctx=canvas.getContext('2d');" +
                                 "ctx.fillStyle='red';" +
                                 "ctx.fillRect(0,0,2000,2000);" +
                                 "ctx.fillStyle='white';" +
                                 "ctx.font='100px Arial';" +
                                 "ctx.fillText('High DPI', 100, 1000);" +
                                 "</script>" +
                                 "</body></html>";

            // Base URI for the HTML content
            string baseUri = "about:blank";

            // Configure image save options with 300 DPI
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Output file path
            string outputPath = "high_res_output.jpg";

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine("Image saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}