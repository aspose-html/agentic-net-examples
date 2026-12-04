// Convert an SVG file to DOCX with custom size 8x10 inches and 0.5-inch margins.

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
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // 8 inches x 10 inches (72 points per inch)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(576, 720);
            // 0.5-inch margins on all sides
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5));
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine("SVG successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}