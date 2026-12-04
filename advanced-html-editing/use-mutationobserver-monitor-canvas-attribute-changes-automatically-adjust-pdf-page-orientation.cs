// Use MutationObserver to monitor attribute changes on canvas and automatically adjust PDF page orientation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Output PDF path
            string outputPath = "output.pdf";

            // Create an empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)400;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Add a script that observes attribute changes on the canvas
            var script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.SetAttribute("type", "text/javascript");
            script.TextContent = @"
                var canvas = document.querySelector('canvas');
                var observer = new MutationObserver(function(mutations) {
                    mutations.forEach(function(mutation) {
                        if (mutation.type === 'attributes') {
                            var w = canvas.width;
                            var h = canvas.height;
                            if (w > h) {
                                canvas.setAttribute('data-orientation', 'landscape');
                            } else {
                                canvas.setAttribute('data-orientation', 'portrait');
                            }
                        }
                    });
                });
                observer.observe(canvas, { attributes: true });
            ";
            document.Body.AppendChild(script);

            // Change canvas attributes to trigger the observer
            canvas.Width = (ulong)800;
            canvas.Height = (ulong)600;

            // Retrieve the orientation set by the observer
            string orientation = canvas.GetAttribute("data-orientation") ?? "portrait";

            // Configure PDF page size based on orientation
            Aspose.Html.Drawing.Size pageSize;
            if (orientation.Equals("landscape", StringComparison.OrdinalIgnoreCase))
            {
                // Landscape: swap width and height (A4 landscape)
                pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Unit.FromMillimeters(297),
                    Aspose.Html.Drawing.Unit.FromMillimeters(210));
            }
            else
            {
                // Portrait: standard A4
                pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Unit.FromMillimeters(210),
                    Aspose.Html.Drawing.Unit.FromMillimeters(297));
            }

            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            var pdfPage = new Aspose.Html.Drawing.Page();
            pdfPage.Size = pageSize;
            pdfOptions.PageSetup.AnyPage = pdfPage;

            // Convert the HTML document to PDF with the configured options
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("PDF generated at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}