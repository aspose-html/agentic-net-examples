// Using supplied local HTML, create a style element with -aspose- page count function, append to head, render PDF.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.pdf";

                // Create a minimal HTML file if it does not exist
                if (!System.IO.File.Exists(inputPath))
                {
                    string html = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, html);
                }

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

                // Create a style element with Aspose page count function
                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = "@page { counter-increment: page; } .aspose-page-number:before { content: counter(page); }";

                // Append the style element to the head
                Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
                if (heads.Length > 0)
                {
                    Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)heads[0];
                    head.AppendChild(style);
                }

                // Configure PDF rendering options
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.27f),
                    Aspose.Html.Drawing.Length.FromInches(11.69f));
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize);
                options.PageSetup.AnyPage = page;
                options.BackgroundColor = System.Drawing.Color.White;

                // Render the document to PDF
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath))
                {
                    document.RenderTo(device);
                }

                System.Console.WriteLine("PDF generated at: " + System.IO.Path.GetFullPath(outputPath));
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}