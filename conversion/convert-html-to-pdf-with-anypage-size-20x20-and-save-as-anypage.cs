// Convert HTML to PDF with AnyPage set to Size(20,20) and save as anypage.pdf.

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string html = "<html><body><h1>Hello World</h1></body></html>";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(20f),
                    Aspose.Html.Drawing.Length.FromInches(20f));

                Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(0);
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, "anypage.pdf");
                System.Console.WriteLine("PDF saved successfully as anypage.pdf");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}