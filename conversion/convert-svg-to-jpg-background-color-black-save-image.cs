// Convert an SVG file to JPG with BackgroundColor set to black and save the image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path and output JPG file path
            string documentPath = "sample.svg";
            string savePath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                System.IO.File.WriteAllText(documentPath, svgContent);
            }

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.Black;
            options.UseAntialiasing = true;

            // Convert SVG to JPG
            Aspose.Html.Converters.Converter.ConvertSVG(documentPath, options, savePath);

            Console.WriteLine("SVG has been successfully converted to JPG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}