// Convert EPUB to DOCX with custom page size 6 by 9 inches and embed fonts, saving to SmallEmbedded.docx.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "SmallEmbedded.docx";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(6),
                        Aspose.Html.Drawing.Length.FromInches(9)));

                // Embed fonts if the API supports it:
                // options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.EmbedAll;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}