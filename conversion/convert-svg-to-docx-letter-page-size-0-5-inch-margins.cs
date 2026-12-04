// Convert an SVG file to DOCX with Letter page size and 0.5-inch margins.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "input.svg";
            string savePath = "output.docx";

            var document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            var size = new Aspose.Html.Drawing.Size(612, 792); // Letter size in points (8.5" x 11")
            var margin = new Aspose.Html.Drawing.Margin(36, 36, 36, 36); // 0.5" margins (36 points)
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}