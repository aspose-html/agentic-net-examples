// Convert SVG to BMP using ImageSaveOptions where PageSetup page size is set to Letter and margins are 0.5 in.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.svg";
            string outputPath = "output.bmp";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(612, 792),
                new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5))
            );

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            System.Console.WriteLine("SVG converted to BMP successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}