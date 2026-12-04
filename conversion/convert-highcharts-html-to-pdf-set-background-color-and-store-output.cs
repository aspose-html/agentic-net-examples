// Convert Highcharts HTML to PDF using Converter.ConvertHTML, set PdfSaveOptions.BackgroundColor, and store the PDF output.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string savePath = "output.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><script src=\"https://code.highcharts.com/highcharts.js\"></script></head><body><div id=\"container\" style=\"width:600px;height:400px;\"></div><script>Highcharts.chart('container',{title:{text:'Sample Chart'},series:[{data:[1,3,2,4]}]});</script></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            System.Console.WriteLine("PDF saved to " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}