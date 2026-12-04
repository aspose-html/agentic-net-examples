// Configure Css.MediaType set to Print for XPS conversion from MHTML and save the result.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.xps";

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);
            try
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                System.Console.WriteLine("Conversion completed successfully.");
            }
            finally
            {
                stream.Dispose();
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}