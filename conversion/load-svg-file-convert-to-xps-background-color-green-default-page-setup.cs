// Load an SVG file and convert to XPS with BackgroundColor set to Color.Green and default page setup.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "sample.svg";
                string outputPath = "output.xps";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(
                        sourcePath,
                        "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>"
                    );
                }

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.HorizontalResolution = 96;
                    options.VerticalResolution = 96;
                    options.BackgroundColor = System.Drawing.Color.Green;

                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                }

                Console.WriteLine("SVG successfully converted to XPS.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}