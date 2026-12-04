// Convert an SVG file to PNG with transparent background and antialiasing enabled, save as transparent_aa.png.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "transparent_aa.png";

            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Transparent;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            System.Console.WriteLine("SVG converted to PNG with transparent background and antialiasing.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}