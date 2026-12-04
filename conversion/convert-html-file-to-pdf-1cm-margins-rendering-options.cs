// Convert an HTML file to PDF with 1cm margins applied via rendering options.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Create PDF save options with 1cm margins
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Define page size (A4)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.27f),
                Aspose.Html.Drawing.Length.FromInches(11.69f));

            // Define margins (1 cm on each side)
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromCentimeters(1),
                Aspose.Html.Drawing.Length.FromCentimeters(1),
                Aspose.Html.Drawing.Length.FromCentimeters(1),
                Aspose.Html.Drawing.Length.FromCentimeters(1));

            // Create page with size and margin
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);

            // Apply page setup to options
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}