// Convert an SVG stream to XPS by supplying XpsSaveOptions to Converter.ConvertSVG() for rendering.

namespace AsposeHtmlSvgToXpsExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                string tempSvgPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "sample.svg");
                System.IO.File.WriteAllText(tempSvgPath, svgContent);
                string outputPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "output.xps");
                var options = new Aspose.Html.Saving.XpsSaveOptions();
                Aspose.Html.Converters.Converter.ConvertSVG(tempSvgPath, options, outputPath);
                System.Console.WriteLine("SVG converted to XPS successfully. Output: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}