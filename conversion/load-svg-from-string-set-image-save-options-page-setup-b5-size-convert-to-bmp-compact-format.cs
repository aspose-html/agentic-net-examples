// Load SVG from a string, set ImageSaveOptions.PageSetup to B5 size, and convert to BMP for compact format.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // SVG content as a string
            string code = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"green\" /></svg>";

            // Output BMP file path
            string savePath = "output.bmp";

            // Create image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Set page size to B5 (176mm x 250mm)
            Aspose.Html.Drawing.Size b5Size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromMillimeters(176),
                Aspose.Html.Drawing.Unit.FromMillimeters(250));

            options.PageSetup.AnyPage.Size = b5Size;

            // Convert SVG string to BMP file
            Aspose.Html.Converters.Converter.ConvertSVG(code, ".", options, savePath);

            Console.WriteLine("SVG has been successfully converted to BMP at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}