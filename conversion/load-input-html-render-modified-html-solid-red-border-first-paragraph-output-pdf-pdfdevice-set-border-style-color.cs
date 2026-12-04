// Load input.html, render modified HTML with solid red border on first paragraph to output.pdf using PdfDevice after setting border style and color.

using System;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.html";
                string outputPath = "output.pdf";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<html><body><p>Sample paragraph.</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                // Load the HTML document from file
                var document = new Aspose.Html.HTMLDocument(inputPath);

                // Get the first <p> element and set a solid red border
                var paragraphs = document.GetElementsByTagName("p");
                if (paragraphs.Length > 0)
                {
                    var firstParagraph = paragraphs[0] as Aspose.Html.HTMLElement;
                    if (firstParagraph != null)
                    {
                        firstParagraph.Style.Border = "2px solid red";
                    }
                }

                // Render the modified document to PDF
                using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
                {
                    document.RenderTo(device);
                }

                Console.WriteLine("PDF generated at: " + outputPath);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}