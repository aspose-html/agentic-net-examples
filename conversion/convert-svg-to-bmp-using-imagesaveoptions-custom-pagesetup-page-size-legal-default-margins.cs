// Convert SVG to BMP using ImageSaveOptions with custom PageSetup page size Legal and default margins.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "input.svg";
            string outputPath = "output.bmp";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            // Legal size: 8.5 x 14 inches (assuming 96 DPI => 816 x 1344 pixels)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(816, 1344),
                new Aspose.Html.Drawing.Margin());

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            Console.WriteLine("SVG has been successfully converted to BMP.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}