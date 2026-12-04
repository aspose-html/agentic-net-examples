// Apply a uniform 1‑centimeter right margin to all DOCX outputs by configuring DocRenderingOptions globally.

using System;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><body><h1>Hello, World!</h1></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create DOCX save options
            var docOptions = new Aspose.Html.Saving.DocSaveOptions();
            docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Define a right margin of 1 centimeter
            var rightMargin = Aspose.Html.Drawing.Unit.FromCentimeters(1);
            var zeroMargin = Aspose.Html.Drawing.Unit.FromCentimeters(0);
            var margin = new Aspose.Html.Drawing.Margin(zeroMargin, zeroMargin, rightMargin, zeroMargin);

            // Define a page (size placeholder)
            var pageSize = new Aspose.Html.Drawing.Size(0, 0);
            var page = new Aspose.Html.Drawing.Page(pageSize, margin);

            // Apply the page setup globally for DOCX output
            docOptions.PageSetup.AnyPage = page;

            // Output path
            string outputPath = "output.docx";

            // Convert HTML to DOCX with the configured options
            Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}