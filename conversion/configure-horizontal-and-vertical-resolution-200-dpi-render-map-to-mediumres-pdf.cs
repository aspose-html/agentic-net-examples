// Configure HorizontalResolution and VerticalResolution to 200 DPI, render map.html to MediumRes.pdf.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "map.html";
            string outputPath = "MediumRes.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Map</title></head><body><h1>Sample Map</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);
            System.Console.WriteLine("PDF generated at " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}