// Convert an SVG file to JPG with UseAntialiasing false and BackgroundColor Black, then save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input SVG and output JPG paths
            System.String sourcePath = "input.svg";
            System.String outputPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.String svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='red' /></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = false;
            options.BackgroundColor = System.Drawing.Color.Black;

            // Convert SVG to JPG
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to JPG: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}