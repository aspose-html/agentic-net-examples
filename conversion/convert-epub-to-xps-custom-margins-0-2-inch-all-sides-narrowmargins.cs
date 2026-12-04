// Convert EPUB to XPS with custom margins of 0.2 inch all sides, saving to NarrowMargins.xps.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(794, 1123),
                new Aspose.Html.Drawing.Margin(19, 19, 19, 19));

            options.PageSetup.AnyPage = page;
            options.BackgroundColor = System.Drawing.Color.White;

            string outputPath = "NarrowMargins.xps";
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}