// Load SVG from a string, set ImageSaveOptions.PageSetup to A5 size, and convert to GIF for booklet format.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svg = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            string outputPath = "output.gif";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page();
            options.PageSetup.AnyPage.Size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromMillimeters(148),
                Aspose.Html.Drawing.Unit.FromMillimeters(210));
            options.PageSetup.AnyPage.Margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromMillimeters(0));

            Aspose.Html.Converters.Converter.ConvertSVG(svg, options, outputPath);
            Console.WriteLine("SVG has been converted to GIF at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}