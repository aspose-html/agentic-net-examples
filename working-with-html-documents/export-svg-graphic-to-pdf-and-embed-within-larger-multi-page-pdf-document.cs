// Export an SVG graphic to PDF and embed it within a larger multi‑page PDF document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG graphic embedded in HTML with a page break
            string htmlContent = @"
                <html>
                <body>
                    <svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
                        <rect width='200' height='200' fill='lightblue' />
                        <circle cx='100' cy='100' r='80' fill='orange' />
                        <text x='100' y='115' font-size='30' text-anchor='middle' fill='white'>SVG</text>
                    </svg>
                    <div style='page-break-after:always;'></div>
                    <h1>Second Page</h1>
                    <p>This is additional content on the second page of the PDF document.</p>
                </body>
                </html>";

            // Create HTML document from the inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set up PDF rendering options (A4 size)
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(595, 842)); // Width x Height in points

            // Create PDF device with output path
            var outputPath = "output.pdf";
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render the document (which includes the SVG) to PDF
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}