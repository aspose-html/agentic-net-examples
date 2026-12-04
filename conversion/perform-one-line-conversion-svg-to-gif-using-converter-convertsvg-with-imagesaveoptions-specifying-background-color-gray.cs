// Perform one-line conversion of SVG to GIF using Converter.ConvertSVG with ImageSaveOptions specifying background color Gray.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.svg";
                string outputPath = "output.gif";

                if (!System.IO.File.Exists(inputPath))
                {
                    string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                    System.IO.File.WriteAllText(inputPath, svgContent);
                }

                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.BackgroundColor = System.Drawing.Color.Gray;

                Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

                System.Console.WriteLine("SVG converted to GIF successfully: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}