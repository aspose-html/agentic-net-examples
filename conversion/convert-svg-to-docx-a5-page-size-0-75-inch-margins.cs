// Convert an SVG file to DOCX with A5 page size and 0.75-inch margins.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "input.svg";
            string savePath = "output.docx";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // A5 size: 5.83in x 8.27in => 420pt x 595pt (1in = 72pt)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(420, 595);
            // Margins: 0.75in => 54pt
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(54, 54, 54, 54);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine("SVG successfully converted to DOCX: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}