// Convert an SVG file to PDF with BackgroundColor set to DarkBlue and save the PDF.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Input SVG file path
                string svgPath = "sample.svg";
                // Output PDF file path
                string pdfPath = "result.pdf";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(svgPath))
                {
                    string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                    System.IO.File.WriteAllText(svgPath, svgContent);
                }

                // Configure PDF saving options with a dark blue background
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.BackgroundColor = System.Drawing.Color.DarkBlue;

                // Convert the SVG to PDF
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);

                System.Console.WriteLine("SVG successfully converted to PDF: " + pdfPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error during conversion: " + ex.Message);
            }
        }
    }
}