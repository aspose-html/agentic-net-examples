// Load an SVG file and convert to XPS with resolution set to 200 DPI and default page setup.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "sample.svg";
                string outputPath = "output.xps";

                if (!System.IO.File.Exists(sourcePath))
                {
                    string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                    System.IO.File.WriteAllText(sourcePath, svgContent);
                }

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.HorizontalResolution = 200;
                    options.VerticalResolution = 200;
                    options.BackgroundColor = System.Drawing.Color.AliceBlue;

                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                }

                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}