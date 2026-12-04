// Use ConvertHTML with XpsRenderingOptions to produce XPS files from HTML while applying custom bottom margin.

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.html";
            string savePath = "output.xps";

            // Create a simple HTML file if it doesn't exist
            if (!System.IO.File.Exists(documentPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                System.IO.File.WriteAllText(documentPath, htmlContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Set custom bottom margin (1 inch) while keeping other margins zero
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5f),
                    Aspose.Html.Drawing.Length.FromInches(11f)),
                new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(0),
                    Aspose.Html.Drawing.Length.FromInches(0),
                    Aspose.Html.Drawing.Length.FromInches(0),
                    Aspose.Html.Drawing.Length.FromInches(1)));

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            System.Console.WriteLine("Conversion to XPS completed successfully. Output: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}