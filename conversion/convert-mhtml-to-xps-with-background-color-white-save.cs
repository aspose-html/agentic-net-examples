// Convert MHTML to XPS with BackgroundColor set to white, then save.

namespace AsposeHtmlMhtmlToXpsExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.mhtml";
                string outputPath = System.IO.Path.Combine("output", "result.xps");
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPath));

                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.BackgroundColor = System.Drawing.Color.White;
                    options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(
                            Aspose.Html.Drawing.Length.FromInches(8.3f),
                            Aspose.Html.Drawing.Length.FromInches(5.8f)),
                        new Aspose.Html.Drawing.Margin(0));

                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                System.Console.WriteLine("MHTML successfully converted to XPS.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}