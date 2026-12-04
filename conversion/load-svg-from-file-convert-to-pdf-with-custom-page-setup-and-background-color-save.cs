// Load SVG from a file, convert to PDF with custom PageSetup and BackgroundColor, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            // Configure PDF save options with custom page setup and background color
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Page size (e.g., A4: 595x842 points) and uniform margin of 20 points
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842);
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(20, 20, 20, 20);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            options.PageSetup.AnyPage = page;
            options.BackgroundColor = System.Drawing.Color.LightGray;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}