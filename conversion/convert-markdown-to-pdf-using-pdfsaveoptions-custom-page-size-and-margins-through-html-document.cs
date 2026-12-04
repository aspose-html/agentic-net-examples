// Convert a Markdown file to a PDF using PdfSaveOptions with custom page size and margins through an intermediate HTMLDocument.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "sample.md";
                string savePath = "output.pdf";

                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown file.\n\n- Item 1\n- Item 2");
                }

                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5f),
                    Aspose.Html.Drawing.Length.FromInches(11f));

                Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(0.5f));

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                System.Console.WriteLine("Markdown converted to PDF successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}