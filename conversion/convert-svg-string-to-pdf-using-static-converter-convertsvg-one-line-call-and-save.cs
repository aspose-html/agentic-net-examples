// Convert an SVG string to PDF using static Converter.ConvertSVG one-line call and save.

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            string outputPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, options, outputPath);
            System.Console.WriteLine("SVG converted to PDF successfully: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}