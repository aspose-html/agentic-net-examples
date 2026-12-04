// Render HTML to XPS with custom left margin of 10 millimeters by adjusting XpsRenderingOptions.MarginLeft.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlContent = "<html><body><h1>Hello XPS</h1></body></html>";
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(inputPath, htmlContent);

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure XPS save options with custom left margin (10 mm)
            var options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.White;

            var leftMargin = Aspose.Html.Drawing.Unit.FromMillimeters(10);
            var zeroMargin = Aspose.Html.Drawing.Unit.FromMillimeters(0);
            var margin = new Aspose.Html.Drawing.Margin(leftMargin, zeroMargin, zeroMargin, zeroMargin);

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8),
                Aspose.Html.Drawing.Length.FromInches(11));

            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize, margin);

            // Convert HTML to XPS
            string outputPath = Path.Combine(Path.GetTempPath(), "output.xps");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. XPS saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}