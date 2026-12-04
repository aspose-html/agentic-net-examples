// Convert MHTML to JPEG image with ImageSaveOptions.HorizontalResolution and VerticalResolution set to 200 DPI.

class Program
{
    static void Main()
    {
        try
        {
            System.IO.Stream stream = System.IO.File.OpenRead("input.mhtml");
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, "output.jpg");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}