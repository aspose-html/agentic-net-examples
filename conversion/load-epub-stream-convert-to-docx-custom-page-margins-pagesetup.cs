// Load EPUB stream and convert to DOCX with custom page margins defined in PageSetup, saving to Margins.docx.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "Margins.docx";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(595, 842),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Unit.FromInches(1.0),
                        Aspose.Html.Drawing.Unit.FromInches(1.0),
                        Aspose.Html.Drawing.Unit.FromInches(1.0),
                        Aspose.Html.Drawing.Unit.FromInches(1.0)));

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}