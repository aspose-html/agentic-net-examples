// Convert an SVG file to PNG with antialiasing enabled, navy background, and 150 DPI.

public class Program
{
    public static void Main()
    {
        try
        {
            System.String svgPath = "sample.svg";
            System.String pngPath = "output.png";

            // Create a simple SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                System.String svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='red' /></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;
            options.BackgroundColor = System.Drawing.Color.Navy;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pngPath);
            System.Console.WriteLine("SVG successfully converted to PNG: " + pngPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}