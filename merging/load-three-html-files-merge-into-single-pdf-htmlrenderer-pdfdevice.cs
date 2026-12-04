// Load three HTML files, merge them into a single PDF using HtmlRenderer and PdfDevice.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Input HTML file paths
                string inputPath1 = "input1.html";
                string inputPath2 = "input2.html";
                string inputPath3 = "input3.html";
                // Output PDF path
                string outputPath = "merged.pdf";

                // Create sample HTML files if they do not exist
                if (!System.IO.File.Exists(inputPath1))
                {
                    System.IO.File.WriteAllText(inputPath1, "<html><body><h1>Document 1</h1><p>First document content.</p></body></html>");
                }
                if (!System.IO.File.Exists(inputPath2))
                {
                    System.IO.File.WriteAllText(inputPath2, "<html><body><h1>Document 2</h1><p>Second document content.</p></body></html>");
                }
                if (!System.IO.File.Exists(inputPath3))
                {
                    System.IO.File.WriteAllText(inputPath3, "<html><body><h1>Document 3</h1><p>Third document content.</p></body></html>");
                }

                // Load HTML documents
                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(inputPath1);
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(inputPath2);
                Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(inputPath3);

                // Initialize renderer and PDF device
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);

                // Render and merge documents into a single PDF
                renderer.Render(device, document1, document2, document3);

                System.Console.WriteLine("Merged PDF saved to: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}