// Load HTML, set CssOptions.MediaType to MediaType.Print, render PDF with background color, and save file.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Define input and output paths
                string htmlPath = "sample.html";
                string pdfPath = "output.pdf";

                // Create a minimal HTML file if it does not exist
                if (!System.IO.File.Exists(htmlPath))
                {
                    System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
                }

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                // Configure PDF save options
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Convert HTML to PDF
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}