// Load brochure.html using HTMLDocument, set XpsSaveOptions BackgroundColor to LightGray, convert to XPS, and save colored.xps.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "brochure.html";
                string savePath = "colored.xps";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.LightGray;
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}