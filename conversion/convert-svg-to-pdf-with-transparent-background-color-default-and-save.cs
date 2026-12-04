// Convert an SVG file to PDF with BackgroundColor set to transparent (default) and save.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Transparent;

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}