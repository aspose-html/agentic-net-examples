// Create an HTML document, add a style block with media queries, and test rendering on different widths.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.pdf";

            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a style element with media queries
            Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = @"
                .box {
                    width: 100%;
                    height: 100px;
                    line-height: 100px;
                    text-align: center;
                    color: white;
                    font-family: Arial, sans-serif;
                }
                @media (max-width: 400px) {
                    .box { background: red; }
                }
                @media (min-width: 401px) {
                    .box { background: green; }
                }
            ";
            document.Body.AppendChild(style);

            // Add a div that will be styled by the media queries
            Aspose.Html.Dom.Element div = document.CreateElement("div");
            div.SetAttribute("class", "box");
            div.TextContent = "Responsive Box";
            document.Body.AppendChild(div);

            // Render the document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}