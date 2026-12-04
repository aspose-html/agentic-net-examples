// Convert an SVG file to PNG with transparent background, save as transparent_bg.png.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>");
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;
            options.BackgroundColor = System.Drawing.Color.Transparent;
            options.UseAntialiasing = true;

            string outputPath = "transparent_bg.png";

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG converted to PNG with transparent background successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}