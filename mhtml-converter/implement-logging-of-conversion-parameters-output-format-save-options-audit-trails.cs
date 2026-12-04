// Implement logging of conversion parameters such as output format and save options for audit trails.

public class Program
{
    public static void Main()
    {
        try
        {
            // Input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.White;

            // Log conversion parameters for audit trail
            System.Console.WriteLine("Conversion parameters:");
            System.Console.WriteLine($"  Input file      : {inputPath}");
            System.Console.WriteLine($"  Output file     : {outputPath}");
            System.Console.WriteLine($"  Output format   : PDF");
            System.Console.WriteLine($"  BackgroundColor : {options.BackgroundColor}");

            // Perform conversion and measure duration
            System.Diagnostics.Stopwatch conversionTimer = System.Diagnostics.Stopwatch.StartNew();
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);
            conversionTimer.Stop();

            System.Console.WriteLine($"Conversion completed in {conversionTimer.Elapsed.TotalSeconds:F2} seconds.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}