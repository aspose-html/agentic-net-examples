// Convert an SVG file to PDF with custom PageSetup margins of 0.5 cm and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output folders
            string inputFolder = "Input";
            string outputFolder = "Output";
            if (!System.IO.Directory.Exists(inputFolder))
                System.IO.Directory.CreateDirectory(inputFolder);
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            // Create a minimal SVG file if it does not exist
            string svgPath = System.IO.Path.Combine(inputFolder, "sample.svg");
            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            // Define output PDF path
            string pdfPath = System.IO.Path.Combine(outputFolder, "sample.pdf");

            // Configure PDF save options with 0.5 cm margins
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromCentimeters(0.5));
            // Preserve existing page size, apply custom margin
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                options.PageSetup.AnyPage.Size,
                margin);

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);

            Console.WriteLine("SVG has been successfully converted to PDF with custom margins.");
            Console.WriteLine("Output file: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}