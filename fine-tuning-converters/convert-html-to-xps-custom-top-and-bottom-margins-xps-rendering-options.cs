// Convert HTML to XPS using XpsRenderingOptions to define custom top and bottom margins.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string documentPath = "sample.html";
            string savePath = "output.xps";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(documentPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(documentPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Configure XPS save options with custom margins
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.White;

            // Define page size (8.3 x 11.7 inches) and margins (left/right 0.5", top/bottom 1")
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(0.5f), // left
                Aspose.Html.Drawing.Unit.FromInches(1.0f), // top
                Aspose.Html.Drawing.Unit.FromInches(0.5f), // right
                Aspose.Html.Drawing.Unit.FromInches(1.0f)  // bottom
            );

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.3f),
                    Aspose.Html.Drawing.Length.FromInches(11.7f)
                ),
                margin
            );

            options.PageSetup.AnyPage = page;

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            System.Console.WriteLine("HTML has been successfully converted to XPS with custom margins.");
            System.Console.WriteLine($"Output file: {Path.GetFullPath(savePath)}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred during conversion:");
            System.Console.WriteLine(ex.Message);
        }
    }
}